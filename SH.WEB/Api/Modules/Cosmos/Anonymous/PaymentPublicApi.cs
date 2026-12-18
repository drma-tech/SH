using SH.Common.Models.Subscription;
using SH.WEB.Api.Core;

namespace SH.WEB.Api.Modules.Cosmos.Anonymous
{
    public class PaymentPublicApi(IHttpClientFactory factory) : ApiCosmos<PaymentConfigurations>(factory, ApiType.Anonymous, key: null, [], ApiContext.Default.PaymentConfigurations)
    {
        public async Task<PaymentConfigurations?> GetConfigurations(PaymentProvider provider, CancellationToken cancellationToken)
        {
            return await GetAsync($"public/payment/configurations?provider={provider}", setNewVersion: false, states: [], cancellationToken);
        }

        public async Task<bool> StripeValidateSession(string id, CancellationToken cancellationToken)
        {
            return await GetBoolAsync($"public/stripe/validate-session/{id}", cancellationToken);
        }
    }
}
