using SH.WEB.Api.Core;

namespace SH.WEB.Api.Modules.External
{
    public class IpInfoApi(IHttpClientFactory factory) : ApiExternal(factory)
    {
        public async Task<string?> GetCountry(CancellationToken cancellationToken)
        {
            try
            {
                return await GetStringAsync("public/country", cancellationToken);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}