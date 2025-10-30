using System.Text.Json;
using System.Text.Json.Serialization;

namespace AS4_Demo.Models
{
    public class Base64ByteArrayConverter : JsonConverter<byte[]>
    {
        public override byte[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var base64String = reader.GetString();
                if (string.IsNullOrEmpty(base64String))
                    return Array.Empty<byte>();
                
                try
                {
                    return Convert.FromBase64String(base64String);
                }
                catch (FormatException)
                {
                    // If it's not valid Base64, treat it as UTF-8 text
                    return System.Text.Encoding.UTF8.GetBytes(base64String);
                }
            }
            else if (reader.TokenType == JsonTokenType.StartArray)
            {
                // Handle byte array format [1, 2, 3, ...]
                var bytes = new List<byte>();
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    if (reader.TokenType == JsonTokenType.Number)
                    {
                        bytes.Add(reader.GetByte());
                    }
                }
                return bytes.ToArray();
            }
            
            return Array.Empty<byte>();
        }

        public override void Write(Utf8JsonWriter writer, byte[] value, JsonSerializerOptions options)
        {
            if (value == null || value.Length == 0)
            {
                writer.WriteStringValue("");
            }
            else
            {
                writer.WriteStringValue(Convert.ToBase64String(value));
            }
        }
    }
}