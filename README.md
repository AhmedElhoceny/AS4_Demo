# AS4 Demo - Simple AS4 Messaging Solution

This is a simple ASP.NET Core application that demonstrates sending and receiving messages using the AS4 protocol (ebMS3). AS4 is a standard for secure and reliable B2B messaging.

## Features

- ✅ Send AS4 messages to external endpoints
- ✅ Receive AS4 messages via webhook
- ✅ Parse AS4 SOAP messages
- ✅ Generate receipt and error messages
- ✅ REST API endpoints for easy integration
- ✅ Swagger documentation
- ✅ Comprehensive logging

## Project Structure

```
AS4_Demo/
├── Controllers/
│   └── AS4Controller.cs          # Main API controller
├── Models/
│   ├── AS4Message.cs             # AS4 message data models
│   └── AS4RequestResponse.cs     # Request/response models
├── Services/
│   ├── AS4MessageBuilder.cs      # Service to build AS4 SOAP messages
│   └── AS4MessageParser.cs       # Service to parse AS4 messages
├── Program.cs                    # Application startup
├── appsettings.json             # Configuration
└── AS4_Demo.csproj              # Project file
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Running the Application

1. **Clone and navigate to the project:**
   ```bash
   cd c:\Testing\Peppool\AS4_Demo
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Access the API:**
   - Application: `https://localhost:5001` or `http://localhost:5000`
   - Swagger UI: `https://localhost:5001/swagger`

## API Endpoints

### 1. Send AS4 Message
**POST** `/api/as4/send`

Send an AS4 message to an external endpoint.

**Request Body:**
```json
{
  "toPartyId": "recipient-party-id",
  "toEndpoint": "https://external-as4-endpoint.com/receive",
  "service": "demo-service",
  "action": "demo-action",
  "conversationId": "conv-123",
  "refToMessageId": null,
  "payloads": [
    {
      "contentId": "payload1",
      "mimeType": "application/xml",
      "content": "SGVsbG8gV29ybGQ=", // Base64 encoded content
      "filename": "document.xml"
    }
  ],
  "properties": [
    {
      "name": "originalSender",
      "value": "sender@example.com"
    }
  ]
}
```

**Response:**
```json
{
  "success": true,
  "messageId": "12345678-1234-1234-1234-123456789012",
  "errorMessage": null,
  "responseContent": "<?xml version=\"1.0\"?>..."
}
```

### 2. Receive AS4 Message
**POST** `/api/as4/receive`

Webhook endpoint to receive AS4 messages.

**Content-Type:** `application/soap+xml`

**Request Body:** AS4 SOAP message (XML)

**Response:** Receipt message (for UserMessage) or OK (for SignalMessage)

### 3. Build AS4 Message (Testing)
**POST** `/api/as4/build`

Build and preview an AS4 SOAP message without sending it.

**Request Body:** Same as send endpoint

**Response:** Raw AS4 SOAP XML message

### 4. Parse AS4 Message (Testing)
**POST** `/api/as4/parse`

Parse an AS4 SOAP message and extract structured data.

**Content-Type:** `text/plain`

**Request Body:** AS4 SOAP XML message (as string)

**Response:** Parsed AS4Message object

### 5. Get Settings
**GET** `/api/as4/settings`

Get current AS4 configuration settings.

### 6. Health Check
**GET** `/api/as4/health`

Check if the service is running.

## Configuration

Update `appsettings.json` to configure your AS4 settings:

```json
{
  "AS4Settings": {
    "PartyId": "your-party-id",
    "Role": "http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/initiator",
    "Service": "your-service",
    "Action": "your-action",
    "ConversationId": "default-conversation",
    "To": "https://partner-endpoint.com/as4/receive",
    "From": "https://your-domain.com/api/as4/receive"
  }
}
```

## Example Usage

### Example 1: Send a Simple Message

```bash
curl -X POST "https://localhost:5001/api/as4/send" \
  -H "Content-Type: application/json" \
  -d '{
    "toPartyId": "partner-123",
    "toEndpoint": "https://partner.example.com/as4/receive",
    "service": "order-processing",
    "action": "submit-order",
    "conversationId": "order-conv-001",
    "payloads": [
      {
        "contentId": "order-document",
        "mimeType": "application/xml",
        "content": "PG9yZGVyPjxpZD4xMjM8L2lkPjwvb3JkZXI+",
        "filename": "order.xml"
      }
    ],
    "properties": [
      {
        "name": "orderType",
        "value": "purchase"
      }
    ]
  }'
```

### Example 2: Test Message Building

```bash
curl -X POST "https://localhost:5001/api/as4/build" \
  -H "Content-Type: application/json" \
  -d '{
    "toPartyId": "test-party",
    "toEndpoint": "https://test.example.com/as4",
    "service": "test-service",
    "action": "test-action",
    "conversationId": "test-conv",
    "payloads": []
  }'
```

### Example 3: Parse AS4 Message

```bash
curl -X POST "https://localhost:5001/api/as4/parse" \
  -H "Content-Type: text/plain" \
  -d '<?xml version="1.0"?>
<soap:Envelope xmlns:soap="http://www.w3.org/2003/05/soap-envelope" xmlns:eb="http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/">
  <!-- Your AS4 SOAP message here -->
</soap:Envelope>'
```

## AS4 Message Structure

The application generates compliant AS4 messages according to the ebMS3 specification. A typical AS4 message includes:

1. **SOAP Envelope** - Container for the message
2. **SOAP Header** - Contains the ebMS messaging information
3. **UserMessage** - Contains business message data:
   - MessageInfo (ID, timestamp, references)
   - PartyInfo (sender and receiver information)
   - CollaborationInfo (service, action, conversation)
   - MessageProperties (custom properties)
   - PayloadInfo (attachment information)
4. **SOAP Body** - Usually empty for AS4 messages

## Message Flow

### Sending Messages
1. Create `SendMessageRequest` with message details
2. Service builds AS4 SOAP message
3. HTTP POST to target endpoint
4. Process response (receipt or error)

### Receiving Messages
1. AS4 message received at `/api/as4/receive`
2. Message validated and parsed
3. For UserMessage: Process and return receipt
4. For SignalMessage: Log receipt/error and return OK

## Error Handling

The application handles various error scenarios:

- **Invalid message format**: Returns HTTP 400 with error details
- **Network errors**: Returns HTTP 500 with error information
- **Processing errors**: Generates AS4 error signal messages
- **Parsing errors**: Detailed logging and error responses

## Security Considerations

This is a basic implementation for demonstration purposes. For production use, consider:

- **Authentication**: Implement proper authentication mechanisms
- **Authorization**: Add role-based access control
- **Encryption**: Use HTTPS and message-level encryption
- **Digital Signatures**: Implement WS-Security signatures
- **Input Validation**: Enhanced validation of incoming messages
- **Rate Limiting**: Protect against abuse
- **Audit Logging**: Comprehensive audit trails

## Testing with Postman

Import the following Postman collection to test the API:

```json
{
  "info": {
    "name": "AS4 Demo API",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
    {
      "name": "Send AS4 Message",
      "request": {
        "method": "POST",
        "header": [
          {
            "key": "Content-Type",
            "value": "application/json"
          }
        ],
        "body": {
          "mode": "raw",
          "raw": "{\n  \"toPartyId\": \"partner-123\",\n  \"toEndpoint\": \"https://httpbin.org/post\",\n  \"service\": \"demo-service\",\n  \"action\": \"demo-action\",\n  \"conversationId\": \"demo-conv-001\",\n  \"payloads\": [\n    {\n      \"contentId\": \"test-doc\",\n      \"mimeType\": \"text/plain\",\n      \"content\": \"SGVsbG8gV29ybGQ=\",\n      \"filename\": \"hello.txt\"\n    }\n  ],\n  \"properties\": [\n    {\n      \"name\": \"testProperty\",\n      \"value\": \"testValue\"\n    }\n  ]\n}"
        },
        "url": {
          "raw": "{{baseUrl}}/api/as4/send",
          "host": ["{{baseUrl}}"],
          "path": ["api", "as4", "send"]
        }
      }
    }
  ],
  "variable": [
    {
      "key": "baseUrl",
      "value": "https://localhost:5001"
    }
  ]
}
```

## Troubleshooting

### Common Issues

1. **Port already in use**: Change ports in `launchSettings.json`
2. **HTTPS certificate errors**: Use `dotnet dev-certs https --trust`
3. **Content-Type errors**: Ensure correct Content-Type headers for AS4 messages
4. **Parsing errors**: Check XML formatting and AS4 namespace declarations

### Logging

The application provides detailed logging. Check console output for:
- Message building process
- HTTP requests/responses
- Parsing results
- Error details

## License

This project is for demonstration purposes. Use at your own risk.

## Contributing

Feel free to submit issues and enhancement requests!