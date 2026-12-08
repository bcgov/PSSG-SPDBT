using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Spd.Manager.Screening;
using Spd.Utilities.LogonUser;
using Spd.Utilities.LogonUser.Configurations;
using Spd.Utilities.Shared;
using System.Net;
using System.Security.Claims;

namespace Spd.Presentation.Screening
{
    public class UsersMiddleware
    {
        private readonly RequestDelegate next;
        private readonly IDistributedCache cache;
        private readonly IMapper mapper;
        private readonly ILogger<UsersMiddleware> logger;
        private readonly BCeIDAuthenticationConfiguration? bceidConfig;
        private readonly BcscAuthenticationConfiguration? bcscConfig;
        private readonly string OrgUserCacheKeyPrefix = "user-";
        private readonly string ApplicantCacheKeyPrefix = "applicant-";
        private readonly string IdirUserCacheKeyPrefix = "idir-user-";

        public UsersMiddleware(RequestDelegate next, IDistributedCache cache, IConfiguration configuration, IMapper mapper, ILogger<UsersMiddleware> logger)
        {
            this.next = next;
            this.cache = cache;
            this.mapper = mapper;
            this.logger = logger;
            bceidConfig = configuration
                .GetSection(BCeIDAuthenticationConfiguration.Name)
                .Get<BCeIDAuthenticationConfiguration>();

            bcscConfig = configuration
            .GetSection(BcscAuthenticationConfiguration.Name)
            .Get<BcscAuthenticationConfiguration>();
        }

        public async Task InvokeAsync(HttpContext context, IMediator mediator)
        {
            if (IPrincipalExtensions.BCeID_IDENTITY_PROVIDERS.Contains(context.User.GetIdentityProvider()))
            {
                //bceid user
                if (NoUserMiddlewareProcessNeededEndpoints(context) ||
                    context.User.Identity == null ||
                    !context.User.Identity.IsAuthenticated)
                {
                    await next(context);
                    return;
                }

                if (context.Request.Headers.TryGetValue("organization", out var orgIdStr))
                {
                    bool isSuccess = await ProcessBceidUser(orgIdStr, context, mediator);
                    if (isSuccess)
                    {
                        await next(context);
                    }
                }
                else
                {
                    await ReturnError(context, HttpStatusCode.BadRequest, "missing organization in the header.");
                }
            }
            else if (context.User.GetIdentityProvider() == IPrincipalExtensions.IDIR_IDENTITY_PROVIDER)
            {
                //idir user
                bool isSuccess = await ProcessIdirUser(SpdConstants.BcGovOrgId, context, mediator);
                if (isSuccess)
                {
                    await next(context);
                }
            }
            else if (context.User.GetIdentityProvider() == bcscConfig.IdentityProvider)
            {
                //bcsc user
                var applicantInfo = context.User.GetBcscUserIdentityInfo();
                //we need to differentiate if current user-applicant has account in spd db. If yes, add role applicant.
                var appProfile = await cache.GetAsync($"{ApplicantCacheKeyPrefix}{applicantInfo.Sub}",
                    async ct => await mediator.Send(new GetApplicantProfileQuery(applicantInfo.Sub), ct),
                    TimeSpan.FromMinutes(30),
                    context.RequestAborted);

                if (appProfile != null)
                {
                    context.User.AddUpdateClaim(ClaimTypes.Role, "Applicant");
                }
                await next(context);
            }
            else
            {
                await next(context);
            }
        }

        private static bool NoUserMiddlewareProcessNeededEndpoints(HttpContext context)
        {
            var Endpoints = new List<(string method, string path)>
            {
                ("GET", "api/health"),
                ("GET", "api/ministries"),
                ("GET", "api/users/whoami"),
                ("GET", "api/configuration"),
                ("GET", "api/metadata/address"),
                ("GET", "api/org-registrations"),
                ("GET", "api/orgs/access-code"),
                ("POST", "api/anonymous-org-registrations"),
                ("POST", "api/org-registrations"),
                ("POST", "api/user/invitation"),
                ("POST", "api/applicants/invites"),
                ("GET", "api/orgs/add-bceid-primary-users")
            };

            if (context.Request.Path.HasValue)
            {
                foreach (var (method, path) in Endpoints)
                {
                    if (context.Request.Path.Value.Contains(path, StringComparison.OrdinalIgnoreCase) &&
                        method == context.Request.Method)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static async Task ReturnError(HttpContext context, HttpStatusCode statusCode, string msg)
        {
            context.Response.Clear();
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync(msg);
        }

        private async Task<bool> ProcessIdirUser(Guid orgId, HttpContext context, IMediator mediator)
        {
            var idirUserIdentityInfo = context.User.GetIdirUserIdentityInfo();
            var idirUserProfile = await cache.GetAsync($"{IdirUserCacheKeyPrefix}{idirUserIdentityInfo.UserGuid}",
                async ct => await mediator.Send(new GetIdirUserProfileQuery(mapper.Map<IdirUserIdentity>(idirUserIdentityInfo)), ct),
                TimeSpan.FromMinutes(30),
                context.RequestAborted);
            if (idirUserProfile == null) return true;

            logger.LogDebug("ProcessIdirUser -{IdirUserProfile}", idirUserProfile);
            if (idirUserProfile.UserId.HasValue)
                context.User.UpdateUserClaims(idirUserProfile.UserId.ToString()!, orgId.ToString(), "BCGovStaff", idirUserProfile.IsPSA);
            return true;
        }

        private static UserInfo? FindUserInfo(OrgUserProfileResponse? profile, Guid? userGuid, Guid orgId) =>
            profile?.UserInfos?.FirstOrDefault(ui => ui.UserGuid == userGuid && ui.OrgId == orgId);

        private async Task<bool> ProcessBceidUser(string orgIdStr, HttpContext context, IMediator mediator)
        {
            if (!Guid.TryParse(orgIdStr, out Guid orgId))
            {
                await ReturnError(context, HttpStatusCode.BadRequest, "organization is not a valid guid");
                return false;
            }

            var userIdInfo = context.User.GetBceidUserIdentityInfo();

            //validate if the orgId in httpHeader is belong to this user and add the user role to claims.
            var cacheKey = $"{OrgUserCacheKeyPrefix}{userIdInfo.UserGuid}";
            bool builtFresh = false;
            Func<CancellationToken, ValueTask<OrgUserProfileResponse>> buildProfile = async ct =>
            {
                builtFresh = true;
                return await mediator.Send(new GetCurrentUserProfileQuery(mapper.Map<PortalUserIdentity>(userIdInfo)), ct);
            };

            var userProfile = await cache.GetAsync(cacheKey, buildProfile, TimeSpan.FromMinutes(30), context.RequestAborted);
            UserInfo? ui = FindUserInfo(userProfile, userIdInfo.UserGuid, orgId);

            if (ui == null && !builtFresh)
            {
                //the cached profile may be out of date: drop it and rebuild once from the source before rejecting.
                logger.LogInformation(
                    "No match for org {OrgId} in the cached user profile ({Count} entries). Cache entry removed, fetching the profile from Dynamics.",
                    orgId, userProfile?.UserInfos?.Count() ?? 0);
                await cache.RemoveAsync(cacheKey, context.RequestAborted);
                userProfile = await cache.GetAsync(cacheKey, buildProfile, TimeSpan.FromMinutes(30), context.RequestAborted);
                ui = FindUserInfo(userProfile, userIdInfo.UserGuid, orgId);
            }

            if (ui == null)
            {
                //never keep a profile that failed the match, so a transient bad result cannot lock the user out.
                await cache.RemoveAsync(cacheKey, context.RequestAborted);
                logger.LogWarning(
                    "No match for org {OrgId} in the cache or in Dynamics, access denied. Profile entries: {Entries}",
                    orgId,
                    userProfile?.UserInfos?.Select(u => new { u.OrgId, u.UserInfoMsgType, HasUser = u.UserGuid == userIdInfo.UserGuid }));
                await ReturnError(context, HttpStatusCode.Forbidden, userProfile?.UserInfos == null ? "invalid user" : "invalid user or organization");
                return false;
            }
            //add ui to claims
            context.User.UpdateUserClaims(ui.UserId.ToString(), orgId.ToString(), ui.ContactAuthorizationTypeCode.ToString());
            return true;
        }
    }
}