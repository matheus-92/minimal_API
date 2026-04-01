using System.Text.Json.Serialization;
using AOT.SERVICES.User.Requests;

namespace AOT.API.Serialization;

[JsonSerializable(typeof(UserRequest))]
[JsonSerializable(typeof(string))]
public partial class AppJsonContext : JsonSerializerContext
{
}
