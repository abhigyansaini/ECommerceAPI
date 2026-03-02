using System.Text.Json.Serialization;

namespace ECommerce.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Role
    {
        Customer,
        Admin
    }
}
