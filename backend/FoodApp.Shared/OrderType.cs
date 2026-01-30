using System.Text.Json.Serialization;

namespace FoodApp.Shared;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OrderType
{
    EatHere,
    Takeaway
}
