using AS4_Demo.Models;
using System.Xml;

namespace AS4_Demo.Services
{
    public interface IAS4MessageParser
    {
        AS4Message ParseAS4Message(string soapMessage);
        bool IsValidAS4Message(string soapMessage);
        AS4Response CreateReceiptMessage(AS4Message originalMessage);
        AS4Response CreateErrorMessage(AS4Message originalMessage, string errorCode, string description);
    }

    public class AS4MessageParser : IAS4MessageParser
    {
        private readonly ILogger<AS4MessageParser> _logger;

        public AS4MessageParser(ILogger<AS4MessageParser> logger)
        {
            _logger = logger;
        }

        public AS4Message ParseAS4Message(string soapMessage)
        {
            try
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(soapMessage);

                var namespaceManager = new XmlNamespaceManager(xmlDoc.NameTable);
                namespaceManager.AddNamespace("soap", "http://www.w3.org/2003/05/soap-envelope");
                namespaceManager.AddNamespace("eb", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");

                var as4Message = new AS4Message
                {
                    RawContent = soapMessage
                };

                // Parse Messaging header
                var messagingNode = xmlDoc.SelectSingleNode("//eb:Messaging", namespaceManager);
                if (messagingNode == null)
                {
                    throw new InvalidOperationException("Invalid AS4 message: Messaging header not found");
                }

                // Parse UserMessage
                var userMessageNode = messagingNode.SelectSingleNode("eb:UserMessage", namespaceManager);
                if (userMessageNode != null)
                {
                    as4Message.UserMessage = ParseUserMessage(userMessageNode, namespaceManager);
                }

                // Parse SignalMessage
                var signalMessageNode = messagingNode.SelectSingleNode("eb:SignalMessage", namespaceManager);
                if (signalMessageNode != null)
                {
                    as4Message.SignalMessage = ParseSignalMessage(signalMessageNode, namespaceManager);
                }

                // Parse MessageHeader (common for both UserMessage and SignalMessage)
                var messageInfoNode = userMessageNode?.SelectSingleNode("eb:MessageInfo", namespaceManager) ??
                                     signalMessageNode?.SelectSingleNode("eb:MessageInfo", namespaceManager);

                if (messageInfoNode != null)
                {
                    as4Message.MessageHeader = ParseMessageHeader(messageInfoNode, namespaceManager);
                }

                return as4Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing AS4 message");
                throw new InvalidOperationException($"Failed to parse AS4 message: {ex.Message}", ex);
            }
        }

        public bool IsValidAS4Message(string soapMessage)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(soapMessage))
                    return false;

                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(soapMessage);

                var namespaceManager = new XmlNamespaceManager(xmlDoc.NameTable);
                namespaceManager.AddNamespace("soap", "http://www.w3.org/2003/05/soap-envelope");
                namespaceManager.AddNamespace("eb", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");

                // Check for SOAP envelope
                var envelopeNode = xmlDoc.SelectSingleNode("//soap:Envelope", namespaceManager);
                if (envelopeNode == null)
                    return false;

                // Check for ebMS messaging header
                var messagingNode = xmlDoc.SelectSingleNode("//eb:Messaging", namespaceManager);
                if (messagingNode == null)
                    return false;

                // Check for either UserMessage or SignalMessage
                var userMessageNode = messagingNode.SelectSingleNode("eb:UserMessage", namespaceManager);
                var signalMessageNode = messagingNode.SelectSingleNode("eb:SignalMessage", namespaceManager);

                return userMessageNode != null || signalMessageNode != null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Invalid XML in AS4 message validation");
                return false;
            }
        }

        public AS4Response CreateReceiptMessage(AS4Message originalMessage)
        {
            try
            {
                var receiptMessage = BuildReceiptMessage(originalMessage);
                return new AS4Response
                {
                    Success = true,
                    MessageId = Guid.NewGuid().ToString(),
                    ResponseContent = receiptMessage
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating receipt message");
                return new AS4Response
                {
                    Success = false,
                    ErrorMessage = $"Failed to create receipt: {ex.Message}"
                };
            }
        }

        public AS4Response CreateErrorMessage(AS4Message originalMessage, string errorCode, string description)
        {
            try
            {
                var errorMessage = BuildErrorMessage(originalMessage, errorCode, description);
                return new AS4Response
                {
                    Success = false,
                    MessageId = Guid.NewGuid().ToString(),
                    ResponseContent = errorMessage,
                    ErrorMessage = description
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating error message");
                return new AS4Response
                {
                    Success = false,
                    ErrorMessage = $"Failed to create error message: {ex.Message}"
                };
            }
        }

        private UserMessage ParseUserMessage(XmlNode userMessageNode, XmlNamespaceManager namespaceManager)
        {
            var userMessage = new UserMessage();

            // Parse MessageInfo
            var messageInfoNode = userMessageNode.SelectSingleNode("eb:MessageInfo", namespaceManager);
            if (messageInfoNode != null)
            {
                userMessage.MessageInfo = ParseMessageInfo(messageInfoNode, namespaceManager);
            }

            // Parse PartyInfo
            var partyInfoNode = userMessageNode.SelectSingleNode("eb:PartyInfo", namespaceManager);
            if (partyInfoNode != null)
            {
                userMessage.PartyInfo = ParsePartyInfo(partyInfoNode, namespaceManager);
            }

            // Parse CollaborationInfo
            var collaborationInfoNode = userMessageNode.SelectSingleNode("eb:CollaborationInfo", namespaceManager);
            if (collaborationInfoNode != null)
            {
                userMessage.CollaborationInfo = ParseCollaborationInfo(collaborationInfoNode, namespaceManager);
            }

            // Parse MessageProperties
            var messagePropertiesNode = userMessageNode.SelectSingleNode("eb:MessageProperties", namespaceManager);
            if (messagePropertiesNode != null)
            {
                userMessage.MessageProperties = ParseMessageProperties(messagePropertiesNode, namespaceManager);
            }

            // Parse PayloadInfo
            var payloadInfoNode = userMessageNode.SelectSingleNode("eb:PayloadInfo", namespaceManager);
            if (payloadInfoNode != null)
            {
                userMessage.PayloadInfo = ParsePayloadInfo(payloadInfoNode, namespaceManager);
            }

            return userMessage;
        }

        private SignalMessage ParseSignalMessage(XmlNode signalMessageNode, XmlNamespaceManager namespaceManager)
        {
            var signalMessage = new SignalMessage();

            // Parse MessageInfo
            var messageInfoNode = signalMessageNode.SelectSingleNode("eb:MessageInfo", namespaceManager);
            if (messageInfoNode != null)
            {
                signalMessage.MessageInfo = ParseMessageInfo(messageInfoNode, namespaceManager);
            }

            // Parse Receipt
            var receiptNode = signalMessageNode.SelectSingleNode("eb:Receipt", namespaceManager);
            if (receiptNode != null)
            {
                signalMessage.Receipt = new Receipt
                {
                    Content = receiptNode.InnerXml
                };
            }

            // Parse Error
            var errorNode = signalMessageNode.SelectSingleNode("eb:Error", namespaceManager);
            if (errorNode is XmlElement errorElement)
            {
                signalMessage.Error = new Error
                {
                    ErrorCode = errorElement.GetAttribute("errorCode") ?? string.Empty,
                    Severity = errorElement.GetAttribute("severity") ?? string.Empty,
                    ShortDescription = errorElement.GetAttribute("shortDescription") ?? string.Empty,
                    Description = errorElement.InnerText,
                    RefToMessageInError = errorElement.GetAttribute("refToMessageInError")
                };
            }

            return signalMessage;
        }

        private MessageHeader ParseMessageHeader(XmlNode messageInfoNode, XmlNamespaceManager namespaceManager)
        {
            var messageHeader = new MessageHeader();

            var messageIdNode = messageInfoNode.SelectSingleNode("eb:MessageId", namespaceManager);
            if (messageIdNode != null)
            {
                messageHeader.MessageId = messageIdNode.InnerText;
            }

            var refToMessageIdNode = messageInfoNode.SelectSingleNode("eb:RefToMessageId", namespaceManager);
            if (refToMessageIdNode != null)
            {
                messageHeader.RefToMessageId = refToMessageIdNode.InnerText;
            }

            var timestampNode = messageInfoNode.SelectSingleNode("eb:Timestamp", namespaceManager);
            if (timestampNode != null && DateTime.TryParse(timestampNode.InnerText, out var timestamp))
            {
                messageHeader.Timestamp = timestamp;
            }

            return messageHeader;
        }

        private MessageInfo ParseMessageInfo(XmlNode messageInfoNode, XmlNamespaceManager namespaceManager)
        {
            var messageInfo = new MessageInfo();

            var messageIdNode = messageInfoNode.SelectSingleNode("eb:MessageId", namespaceManager);
            if (messageIdNode != null)
            {
                messageInfo.MessageId = messageIdNode.InnerText;
            }

            var refToMessageIdNode = messageInfoNode.SelectSingleNode("eb:RefToMessageId", namespaceManager);
            if (refToMessageIdNode != null)
            {
                messageInfo.RefToMessageId = refToMessageIdNode.InnerText;
            }

            var timestampNode = messageInfoNode.SelectSingleNode("eb:Timestamp", namespaceManager);
            if (timestampNode != null && DateTime.TryParse(timestampNode.InnerText, out var timestamp))
            {
                messageInfo.Timestamp = timestamp;
            }

            return messageInfo;
        }

        private PartyInfo ParsePartyInfo(XmlNode partyInfoNode, XmlNamespaceManager namespaceManager)
        {
            var partyInfo = new PartyInfo();

            var fromNode = partyInfoNode.SelectSingleNode("eb:From", namespaceManager);
            if (fromNode != null)
            {
                partyInfo.From = ParseParty(fromNode, namespaceManager);
            }

            var toNode = partyInfoNode.SelectSingleNode("eb:To", namespaceManager);
            if (toNode != null)
            {
                partyInfo.To = ParseParty(toNode, namespaceManager);
            }

            return partyInfo;
        }

        private Party ParseParty(XmlNode partyNode, XmlNamespaceManager namespaceManager)
        {
            var party = new Party();

            var partyIdNodes = partyNode.SelectNodes("eb:PartyId", namespaceManager);
            if (partyIdNodes != null)
            {
                foreach (XmlNode partyIdNode in partyIdNodes)
                {
                    if (partyIdNode is XmlElement partyIdElement)
                    {
                        party.PartyIds.Add(new PartyId
                        {
                            Type = partyIdElement.GetAttribute("type") ?? string.Empty,
                            Value = partyIdElement.InnerText
                        });
                    }
                }
            }

            var roleNode = partyNode.SelectSingleNode("eb:Role", namespaceManager);
            if (roleNode != null)
            {
                party.Role = roleNode.InnerText;
            }

            return party;
        }

        private CollaborationInfo ParseCollaborationInfo(XmlNode collaborationInfoNode, XmlNamespaceManager namespaceManager)
        {
            var collaborationInfo = new CollaborationInfo();

            var serviceNode = collaborationInfoNode.SelectSingleNode("eb:Service", namespaceManager);
            if (serviceNode != null)
            {
                collaborationInfo.Service = serviceNode.InnerText;
            }

            var actionNode = collaborationInfoNode.SelectSingleNode("eb:Action", namespaceManager);
            if (actionNode != null)
            {
                collaborationInfo.Action = actionNode.InnerText;
            }

            var conversationIdNode = collaborationInfoNode.SelectSingleNode("eb:ConversationId", namespaceManager);
            if (conversationIdNode != null)
            {
                collaborationInfo.ConversationId = conversationIdNode.InnerText;
            }

            return collaborationInfo;
        }

        private MessageProperties ParseMessageProperties(XmlNode messagePropertiesNode, XmlNamespaceManager namespaceManager)
        {
            var messageProperties = new MessageProperties();

            var propertyNodes = messagePropertiesNode.SelectNodes("eb:Property", namespaceManager);
            if (propertyNodes != null)
            {
                foreach (XmlNode propertyNode in propertyNodes)
                {
                    if (propertyNode is XmlElement propertyElement)
                    {
                        messageProperties.Properties.Add(new Property
                        {
                            Name = propertyElement.GetAttribute("name") ?? string.Empty,
                            Type = propertyElement.GetAttribute("type"),
                            Value = propertyElement.InnerText
                        });
                    }
                }
            }

            return messageProperties;
        }

        private List<PayloadInfo> ParsePayloadInfo(XmlNode payloadInfoNode, XmlNamespaceManager namespaceManager)
        {
            var payloadInfoList = new List<PayloadInfo>();

            var partInfoNodes = payloadInfoNode.SelectNodes("eb:PartInfo", namespaceManager);
            if (partInfoNodes != null)
            {
                foreach (XmlNode partInfoNode in partInfoNodes)
                {
                    if (partInfoNode is XmlElement partInfoElement)
                    {
                        var payloadInfo = new PayloadInfo
                        {
                            Href = partInfoElement.GetAttribute("href") ?? string.Empty
                        };

                        var partPropertiesNode = partInfoNode.SelectSingleNode("eb:PartProperties", namespaceManager);
                        if (partPropertiesNode != null)
                        {
                            payloadInfo.PartProperties = ParsePartProperties(partPropertiesNode, namespaceManager);
                            
                            // Extract common properties
                            var mimeTypeProp = payloadInfo.PartProperties.Properties.FirstOrDefault(p => p.Name == "MimeType");
                            if (mimeTypeProp != null)
                            {
                                payloadInfo.MimeType = mimeTypeProp.Value;
                            }
                        }

                        payloadInfoList.Add(payloadInfo);
                    }
                }
            }

            return payloadInfoList;
        }

        private PartProperties ParsePartProperties(XmlNode partPropertiesNode, XmlNamespaceManager namespaceManager)
        {
            var partProperties = new PartProperties();

            var propertyNodes = partPropertiesNode.SelectNodes("eb:Property", namespaceManager);
            if (propertyNodes != null)
            {
                foreach (XmlNode propertyNode in propertyNodes)
                {
                    if (propertyNode is XmlElement propertyElement)
                    {
                        partProperties.Properties.Add(new Property
                        {
                            Name = propertyElement.GetAttribute("name") ?? string.Empty,
                            Type = propertyElement.GetAttribute("type"),
                            Value = propertyElement.InnerText
                        });
                    }
                }
            }

            return partProperties;
        }

        private string BuildReceiptMessage(AS4Message originalMessage)
        {
            var xmlDoc = new XmlDocument();
            
            // Create SOAP envelope
            var envelope = xmlDoc.CreateElement("soap", "Envelope", "http://www.w3.org/2003/05/soap-envelope");
            xmlDoc.AppendChild(envelope);
            envelope.SetAttribute("xmlns:eb", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");

            // Create SOAP header
            var header = xmlDoc.CreateElement("soap", "Header", "http://www.w3.org/2003/05/soap-envelope");
            envelope.AppendChild(header);

            // Create ebMS header
            var messaging = xmlDoc.CreateElement("eb", "Messaging", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messaging.SetAttribute("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope", "true");
            header.AppendChild(messaging);

            // Create SignalMessage
            var signalMessage = xmlDoc.CreateElement("eb", "SignalMessage", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messaging.AppendChild(signalMessage);

            // Message Info
            var messageInfo = xmlDoc.CreateElement("eb", "MessageInfo", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            signalMessage.AppendChild(messageInfo);

            var messageId = xmlDoc.CreateElement("eb", "MessageId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messageId.InnerText = Guid.NewGuid().ToString();
            messageInfo.AppendChild(messageId);

            var timestamp = xmlDoc.CreateElement("eb", "Timestamp", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            timestamp.InnerText = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            messageInfo.AppendChild(timestamp);

            var refToMessageId = xmlDoc.CreateElement("eb", "RefToMessageId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            refToMessageId.InnerText = originalMessage.MessageHeader.MessageId;
            messageInfo.AppendChild(refToMessageId);

            // Receipt
            var receipt = xmlDoc.CreateElement("eb", "Receipt", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            receipt.InnerText = "Message received successfully";
            signalMessage.AppendChild(receipt);

            // Create SOAP body
            var body = xmlDoc.CreateElement("soap", "Body", "http://www.w3.org/2003/05/soap-envelope");
            envelope.AppendChild(body);

            return xmlDoc.OuterXml;
        }

        private string BuildErrorMessage(AS4Message originalMessage, string errorCode, string description)
        {
            var xmlDoc = new XmlDocument();
            
            // Create SOAP envelope
            var envelope = xmlDoc.CreateElement("soap", "Envelope", "http://www.w3.org/2003/05/soap-envelope");
            xmlDoc.AppendChild(envelope);
            envelope.SetAttribute("xmlns:eb", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");

            // Create SOAP header
            var header = xmlDoc.CreateElement("soap", "Header", "http://www.w3.org/2003/05/soap-envelope");
            envelope.AppendChild(header);

            // Create ebMS header
            var messaging = xmlDoc.CreateElement("eb", "Messaging", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messaging.SetAttribute("mustUnderstand", "http://www.w3.org/2003/05/soap-envelope", "true");
            header.AppendChild(messaging);

            // Create SignalMessage
            var signalMessage = xmlDoc.CreateElement("eb", "SignalMessage", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messaging.AppendChild(signalMessage);

            // Message Info
            var messageInfo = xmlDoc.CreateElement("eb", "MessageInfo", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            signalMessage.AppendChild(messageInfo);

            var messageId = xmlDoc.CreateElement("eb", "MessageId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            messageId.InnerText = Guid.NewGuid().ToString();
            messageInfo.AppendChild(messageId);

            var timestamp = xmlDoc.CreateElement("eb", "Timestamp", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            timestamp.InnerText = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            messageInfo.AppendChild(timestamp);

            var refToMessageId = xmlDoc.CreateElement("eb", "RefToMessageId", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            refToMessageId.InnerText = originalMessage.MessageHeader.MessageId;
            messageInfo.AppendChild(refToMessageId);

            // Error
            var error = xmlDoc.CreateElement("eb", "Error", "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/");
            error.SetAttribute("errorCode", errorCode);
            error.SetAttribute("severity", "failure");
            error.SetAttribute("shortDescription", description);
            error.SetAttribute("refToMessageInError", originalMessage.MessageHeader.MessageId);
            error.InnerText = description;
            signalMessage.AppendChild(error);

            // Create SOAP body
            var body = xmlDoc.CreateElement("soap", "Body", "http://www.w3.org/2003/05/soap-envelope");
            envelope.AppendChild(body);

            return xmlDoc.OuterXml;
        }
    }
}