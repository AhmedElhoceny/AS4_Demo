namespace AS4_Demo.Models
{
    public class AS4Message
    {
        public MessageHeader MessageHeader { get; set; } = new();
        public UserMessage? UserMessage { get; set; }
        public SignalMessage? SignalMessage { get; set; }
        public List<PayloadInfo> PayloadInfo { get; set; } = new();
        public string? RawContent { get; set; }
    }

    public class MessageHeader
    {
        public string MessageId { get; set; } = Guid.NewGuid().ToString();
        public string? RefToMessageId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class UserMessage
    {
        public MessageInfo MessageInfo { get; set; } = new();
        public PartyInfo PartyInfo { get; set; } = new();
        public CollaborationInfo CollaborationInfo { get; set; } = new();
        public MessageProperties MessageProperties { get; set; } = new();
        public List<PayloadInfo> PayloadInfo { get; set; } = new();
    }

    public class MessageInfo
    {
        public string MessageId { get; set; } = Guid.NewGuid().ToString();
        public string? RefToMessageId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class PartyInfo
    {
        public Party From { get; set; } = new();
        public Party To { get; set; } = new();
    }

    public class Party
    {
        public List<PartyId> PartyIds { get; set; } = new();
        public string Role { get; set; } = string.Empty;
    }

    public class PartyId
    {
        public string Type { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class CollaborationInfo
    {
        public string Service { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string ConversationId { get; set; } = string.Empty;
    }

    public class MessageProperties
    {
        public List<Property> Properties { get; set; } = new();
    }

    public class Property
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Type { get; set; }
    }

    public class PayloadInfo
    {
        public string Href { get; set; } = string.Empty;
        public PartProperties PartProperties { get; set; } = new();
        public string? ContentId { get; set; }
        public byte[]? Content { get; set; }
        public string? MimeType { get; set; }
    }

    public class PartProperties
    {
        public List<Property> Properties { get; set; } = new();
    }

    public class SignalMessage
    {
        public MessageInfo MessageInfo { get; set; } = new();
        public Receipt? Receipt { get; set; }
        public Error? Error { get; set; }
    }

    public class Receipt
    {
        public string Content { get; set; } = string.Empty;
    }

    public class Error
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? RefToMessageInError { get; set; }
    }
}