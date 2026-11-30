using System.Text.Json;
using System.Text.Json.Serialization;
namespace MovieStore.Extension;
public static class SessionExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        PropertyNameCaseInsensitive = true
    };
    public static void Set<T>(this ISession session, string key, T value) =>
        session.SetString(key, JsonSerializer.Serialize(value, JsonOptions));
    public static T Get<T>(this ISession session, string key) where T : new()
    {
        var value = session.GetString(key);
        if (string.IsNullOrEmpty(value)) return new T();
        return JsonSerializer.Deserialize<T>(value, JsonOptions) ?? new T();
    }
}
