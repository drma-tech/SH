using SH.Common.Models.Auth;
using SH.WEB.Api.Core;

namespace SH.WEB.Api.Modules.Cosmos.Anonymous
{
    public class PublicLoginApi(IHttpClientFactory factory) : ApiCosmos<AuthLogin>(factory, ApiType.Anonymous, key: null, [], ApiContext.Default.AuthLogin)
    {
        public async Task SendEmail(string? email, string? reference, CancellationToken cancellationToken)
        {
            await PostAsync($"public/login/email?email={email}&reference={reference ?? "error"}", cancellationToken);
        }

        public async Task<string?> StatusEmail(string? reference, CancellationToken cancellationToken)
        {
            return await GetStringAsync($"public/login/status?reference={reference ?? "error"}", cancellationToken);
        }
    }
}
