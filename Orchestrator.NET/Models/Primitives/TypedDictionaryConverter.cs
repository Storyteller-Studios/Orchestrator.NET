using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Orchestrator.NET.Models.Primitives
{
    public class TypedDictionaryConverter<TBase>
        : JsonConverter<TypedDictionary<TBase>>
        where TBase : class
    {
        private readonly Dictionary<string, Type> _nameToType = new();
        private readonly Dictionary<Type, string> _typeToName = new();

        public TypedDictionaryConverter(
            params (string Name, Type Type)[] mappings)
        {
            foreach (var (name, type) in mappings)
            {
                _nameToType.Add(name, type);
                _typeToName.Add(type, name);
            }
        }

        public override TypedDictionary<TBase> Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw new JsonException("Expected a JSON object.");

            var result = new TypedDictionary<TBase>();

            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (!_nameToType.TryGetValue(property.Name, out var type))
                    throw new JsonException(
                        $"Unknown type: {property.Name}");

                var typeInfo = options.GetTypeInfo(type);

                var value = property.Value.Deserialize(typeInfo);

                if (value is not TBase item)
                    throw new JsonException(
                        $"Invalid value: {property.Name}");

                if (result.ContainsKey(type))
                    throw new JsonException(
                        $"Duplicate type: {property.Name}");

                result.Add(type, item);
            }

            return result;
        }

        public override void Write(
            Utf8JsonWriter writer,
            TypedDictionary<TBase> value,
            JsonSerializerOptions options)
        {
            writer.WriteStartObject();

            foreach (var pair in value)
            {
                var type = pair.Key;
                var item = pair.Value;

                if (!_typeToName.TryGetValue(type, out var name))
                    throw new JsonException(
                        $"Unknown type: {type.Name}");

                if (item is null || item.GetType() != type)
                    throw new JsonException("Type mismatch.");

                writer.WritePropertyName(name);

                var typeInfo = options.GetTypeInfo(type);

                JsonSerializer.Serialize(writer, item, typeInfo);
            }

            writer.WriteEndObject();
        }
    }
}