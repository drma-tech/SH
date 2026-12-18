using Clerk.BackendAPI;
using Clerk.BackendAPI.Models.Operations;
using SH.Common.Core.Types;
using SH.Common.Models.Auth;

namespace SH.API.Services
{
    internal static class UserService
    {
        public static async Task DeleteUser(CosmosMainRepository repo, string? userId, bool deleteClerk, CancellationToken cancellationToken)
        {
            if (userId.Empty()) throw new InvestigationException("UserId is empty");

            var principal = await repo.ReadItemAsync<AuthPrincipal>(new MainIdentity(MainType.Principal, userId), cancellationToken);

            if (principal != null && principal.StripeCustomerId.NotEmpty())
            {
                var service = new Stripe.CustomerService();
                await service.DeleteAsync(principal.StripeCustomerId, cancellationToken: cancellationToken);
            }

            await repo.DeleteItemAsync<AuthPrincipal>(new MainIdentity(MainType.Principal, userId));
            await repo.DeleteItemAsync<ProfileModel>(new MainIdentity(MainType.Profile, userId));

            if (deleteClerk)
            {
                await DeleteClerkUser(userId);
            }

            //todo: delete userjot account if exists

            //todo: delete jobs records if exists
        }

        public static async Task DeleteClerkUser(string userId)
        {
            var sdk = new ClerkBackendApi(bearerAuth: ApiStartup.Configurations.ClerkAuth!.SecretKey);
            await sdk.Users.DeleteAsync(userId);
        }

#pragma warning disable MA0016 // Prefer using collection abstraction instead of implementation
        public static async Task<GetUserListResponse> ListClerkUsers(List<string>? userIds)
#pragma warning restore MA0016 // Prefer using collection abstraction instead of implementation
        {
            var sdk = new ClerkBackendApi(bearerAuth: ApiStartup.Configurations.ClerkAuth!.SecretKey);

            var request = new GetUserListRequest() { UserId = userIds, Limit = 100 };
            return await sdk.Users.ListAsync(request);
        }
    }
}
