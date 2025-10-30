using System.Text.Json.Serialization;
using System.Text.Json;

namespace AS4_Demo.Models
{
    public class AS4Settings
    {
        public string PartyId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string ConversationId { get; set; } = string.Empty;
        public string MessageId { get; set; } = string.Empty;
        public string RefToMessageId { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
    }

    public class SendMessageRequest
    {
        public string ToPartyId { get; set; } = string.Empty;
        public string ToEndpoint { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string ConversationId { get; set; } = string.Empty;
        public string? RefToMessageId { get; set; }
        public List<MessagePayload> Payloads { get; set; } = new();
        public List<MessageProperty> Properties { get; set; } = new();
    }

    public class MessagePayload
    {
        public string ContentId { get; set; } = string.Empty;
        public string MimeType { get; set; } = "application/octet-stream";
        public string Content { get; set; } = string.Empty;
        public string? Filename { get; set; }
    }

    public class MessageProperty
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Type { get; set; }
    }

    public class AS4Response
    {
        public bool Success { get; set; }
        public string MessageId { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public string? ResponseContent { get; set; }
    }
}