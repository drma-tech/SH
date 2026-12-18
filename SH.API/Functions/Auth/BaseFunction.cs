using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using SH.Common.Core.Requests;
using SH.Common.Core.Types;

namespace SH.API.Functions.Auth;

public class BaseFunction(CosmosMainRepository repo, CosmosColdRepository repoCold)
{
    [Function("DocRemove")]
    public async Task<HttpResponseData?> DocRemove(
         [HttpTrigger(AuthorizationLevel.Anonymous, Method.Post, Route = "base/remove/{doc}")] HttpRequestData req, string doc, CancellationToken cancellationToken)
    {
        var userId = await req.GetUserIdAsync();

        if (doc == "principal")
        {
            await UserService.DeleteUser(repo, userId, deleteClerk: true, cancellationToken);
            await EventService.DeleteEvents(repoCold, userId);
            await LoginService.DeleteLogins(repoCold, userId);
        }
        else if (doc == "clerk")
        {
            await UserService.DeleteClerkUser(userId);
        }

        return null;
    }
}
