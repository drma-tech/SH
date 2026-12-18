using SH.Common.Core.Requests;
using SH.Common.Models.Auth;
using SH.Common.Models.Index;
using SH.Common.Models.Property;
using SH.Common.Models.Subscription;
using SH.Common.Requests;
using System.Text.Json.Serialization;

namespace SH.WEB.Core.Context
{
    [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
    [JsonSerializable(typeof(PaymentConfigurations))]
    [JsonSerializable(typeof(AuthPrincipal))]
    [JsonSerializable(typeof(AuthLogin))]
    [JsonSerializable(typeof(AuthSubscription))]
    [JsonSerializable(typeof(HereJson))]
    [JsonSerializable(typeof(PropertyModel))]
    [JsonSerializable(typeof(IReadOnlyCollection<PropertyModel>))]
    [JsonSerializable(typeof(RoomModel))]
    [JsonSerializable(typeof(ProfileModel))]
    [JsonSerializable(typeof(CountryIndex))]
    [JsonSerializable(typeof(StateIndex))]
    [JsonSerializable(typeof(PropertySearchRequest))]
    [JsonSerializable(typeof(PhotoRequest))]
    [JsonSerializable(typeof(RoomProposal))]
    [JsonSerializable(typeof(RoomOccupation))]
    [JsonSerializable(typeof(RemoveRequest))]
    internal sealed partial class ApiContext : JsonSerializerContext
    {
    }
}
