using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using TestConfig.Domain.Entities;

namespace TestConfig.Infrastructure.Converters;

public abstract class JsonDataConverter<T> : ValueConverter<T, string> where T : class, new()
{
    private static readonly JsonSerializerSettings settings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore
    };

    protected JsonDataConverter() : base(
        v => JsonConvert.SerializeObject(v, settings),
        v => string.IsNullOrEmpty(v)
            ? new T()
            : JsonConvert.DeserializeObject<T>(v, settings) ?? new T())
    {
    }
}

public class JsonSettingsConverter : JsonDataConverter<Settings> { }