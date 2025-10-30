using AS4_Demo.Models;
using System.Text;
using System.Xml;

namespace AS4_Demo.Services
{
    public interface IAS4MessageBuilder
    {
        string BuildAS4Message(SendMessageRequest request, AS4Settings settings);
        Task<string> SendAS4MessageAsync(SendMessageRequest request, AS4Settings settings);
    }

    public class AS4MessageBuilder : IAS4MessageBuilder
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AS4MessageBuilder> _logger;

        public AS4MessageBuilder(HttpClient httpClient, ILogger<AS4MessageBuilder> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public string BuildAS4Message(SendMessageRequest request, AS4Settings settings)
        {
            var messageId = Guid.NewGuid().ToString();
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

            var soapEnvelope = new XmlDocument();
            
            // Create SOAP envelope
            var envelope = soapEnvelope.CreateElement("soap", "Envelope", "http://www.w3.org/2003/05/soap-envelope");
            soapEnvelope.AppendChild(envelope);

            // Add namespaces
            envelope.SetAttribute("xmlns:eb", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            envelope.SetAttribute("xmlns:wsse", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
            envelope.SetAttribute("xmlns:wsu", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");

            // Create SOAP header
            var header = soapEnvelope.CreateElement("soap", "Header", "http://www.w3.org/2003/05/soap-envelope");
            envelope.AppendChild(header);

            // Create ebMS header
            var messaging = soapEnvelope.CreateElement("eb", "Messaging", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messaging.SetAttribute("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope", "true");
            header.AppendChild(messaging);

            // Create UserMessage
            var userMessage = soapEnvelope.CreateElement("eb", "UserMessage", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messaging.AppendChild(userMessage);

            // Message Info
            var messageInfo = soapEnvelope.CreateElement("eb", "MessageInfo", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            userMessage.AppendChild(messageInfo);

            var msgId = soapEnvelope.CreateElement("eb", "MessageId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            msgId.InnerText = messageId;
            messageInfo.AppendChild(msgId);

            var timestampElement = soapEnvelope.CreateElement("eb", "Timestamp", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            timestampElement.InnerText = timestamp;
            messageInfo.AppendChild(timestampElement);

            if (!string.IsNullOrEmpty(request.RefToMessageId))
            {
                var refToMessageId = soapEnvelope.CreateElement("eb", "RefToMessageId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                refToMessageId.InnerText = request.RefToMessageId;
                messageInfo.AppendChild(refToMessageId);
            }

            // Party Info
            var partyInfo = soapEnvelope.CreateElement("eb", "PartyInfo", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            userMessage.AppendChild(partyInfo);

            // From Party
            var from = soapEnvelope.CreateElement("eb", "From", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            partyInfo.AppendChild(from);

            var fromPartyId = soapEnvelope.CreateElement("eb", "PartyId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            fromPartyId.InnerText = settings.PartyId;
            from.AppendChild(fromPartyId);

            var fromRole = soapEnvelope.CreateElement("eb", "Role", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            fromRole.InnerText = settings.Role;
            from.AppendChild(fromRole);

            // To Party
            var to = soapEnvelope.CreateElement("eb", "To", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            partyInfo.AppendChild(to);

            var toPartyId = soapEnvelope.CreateElement("eb", "PartyId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            toPartyId.InnerText = request.ToPartyId;
            to.AppendChild(toPartyId);

            var toRole = soapEnvelope.CreateElement("eb", "Role", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            toRole.InnerText = "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/responder";
            to.AppendChild(toRole);

            // Collaboration Info
            var collaborationInfo = soapEnvelope.CreateElement("eb", "CollaborationInfo", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            userMessage.AppendChild(collaborationInfo);

            var service = soapEnvelope.CreateElement("eb", "Service", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            service.InnerText = request.Service;
            collaborationInfo.AppendChild(service);

            var action = soapEnvelope.CreateElement("eb", "Action", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            action.InnerText = request.Action;
            collaborationInfo.AppendChild(action);

            var conversationId = soapEnvelope.CreateElement("eb", "ConversationId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            conversationId.InnerText = request.ConversationId;
            collaborationInfo.AppendChild(conversationId);

            // Message Properties
            if (request.Properties.Any())
            {
                var messageProperties = soapEnvelope.CreateElement("eb", "MessageProperties", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                userMessage.AppendChild(messageProperties);

                foreach (var prop in request.Properties)
                {
                    var property = soapEnvelope.CreateElement("eb", "Property", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                    property.SetAttribute("name", prop.Name);
                    if (!string.IsNullOrEmpty(prop.Type))
                        property.SetAttribute("type", prop.Type);
                    property.InnerText = prop.Value;
                    messageProperties.AppendChild(property);
                }
            }

            // Payload Info
            if (request.Payloads.Any())
            {
                var payloadInfo = soapEnvelope.CreateElement("eb", "PayloadInfo", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                userMessage.AppendChild(payloadInfo);

                foreach (var payload in request.Payloads)
                {
                    var partInfo = soapEnvelope.CreateElement("eb", "PartInfo", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                    partInfo.SetAttribute("href", $"cid:{payload.ContentId}");
                    payloadInfo.AppendChild(partInfo);

                    var partProperties = soapEnvelope.CreateElement("eb", "PartProperties", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                    partInfo.AppendChild(partProperties);

                    var mimeTypeProperty = soapEnvelope.CreateElement("eb", "Property", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                    mimeTypeProperty.SetAttribute("name", "MimeType");
                    mimeTypeProperty.InnerText = payload.MimeType;
                    partProperties.AppendChild(mimeTypeProperty);

                    if (!string.IsNullOrEmpty(payload.Filename))
                    {
                        var filenameProperty = soapEnvelope.CreateElement("eb", "Property", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
                        filenameProperty.SetAttribute("name", "Filename");
                        filenameProperty.InnerText = payload.Filename;
                        partProperties.AppendChild(filenameProperty);
                    }
                }
            }

            // Create SOAP body
            var body = soapEnvelope.CreateElement("soap", "Body", "http://www.w3.org/2003/05/soap-envelope");
            envelope.AppendChild(body);

            return soapEnvelope.OuterXml;
        }

        public async Task<string> SendAS4MessageAsync(SendMessageRequest request, AS4Settings settings)
        {
            try
            {
                var soapMessage = BuildAS4Message(request, settings);
                _logger.LogInformation("Built AS4 SOAP message: {Message}", soapMessage);

                var content = new StringContent(soapMessage, Encoding.UTF8, "application/soap+xml");
                content.Headers.Add("SOAPAction", "\"http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/test\"");

                var response = await _httpClient.PostAsync(request.ToEndpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("AS4 response: {StatusCode}, Content: {Content}", 
                    response.StatusCode, responseContent);

                return responseContent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending AS4 message");
                throw;
            }
        }
    }
}