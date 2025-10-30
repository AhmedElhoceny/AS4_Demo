#!/bin/bash
# Bash Script to Test AS4 Demo API

BASE_URL="https://localhost:5001"

echo "🚀 Testing AS4 Demo API..."

# Test 1: Health Check
echo ""
echo "1. Testing Health Check..."
if curl -s -k "$BASE_URL/api/as4/health" | grep -q "Healthy"; then
    echo "✅ Health Check: Passed"
else
    echo "❌ Health Check: Failed"
fi

# Test 2: Get Settings
echo ""
echo "2. Testing Get Settings..."
if curl -s -k "$BASE_URL/api/as4/settings" | grep -q "PartyId"; then
    echo "✅ Settings: Retrieved"
else
    echo "❌ Settings: Failed"
fi

# Test 3: Build AS4 Message
echo ""
echo "3. Testing Build AS4 Message..."
BUILD_REQUEST='{
  "toPartyId": "test-party",
  "toEndpoint": "https://httpbin.org/post",
  "service": "test-service",
  "action": "test-action",
  "conversationId": "test-conv-001",
  "payloads": [
    {
      "contentId": "test-doc",
      "mimeType": "text/plain",
      "content": "SGVsbG8gQVM0IFdvcmxkIQ==",
      "filename": "test.txt"
    }
  ],
  "properties": [
    {
      "name": "testProperty",
      "value": "testValue"
    }
  ]
}'

if curl -s -k -X POST "$BASE_URL/api/as4/build" \
   -H "Content-Type: application/json" \
   -d "$BUILD_REQUEST" | grep -q "soap:Envelope"; then
    echo "✅ Build Message: Success"
else
    echo "❌ Build Message: Failed"
fi

# Test 4: Send AS4 Message
echo ""
echo "4. Testing Send AS4 Message..."
if curl -s -k -X POST "$BASE_URL/api/as4/send" \
   -H "Content-Type: application/json" \
   -d "$BUILD_REQUEST" | grep -q "success"; then
    echo "✅ Send Message: Success"
else
    echo "❌ Send Message: Failed"
fi

# Test 5: Parse AS4 Message
echo ""
echo "5. Testing Parse AS4 Message..."
SAMPLE_MESSAGE='<?xml version="1.0"?>
<soap:Envelope xmlns:soap="http://www.w3.org/2003/05/soap-envelope" xmlns:eb="http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/">
    <soap:Header>
        <eb:Messaging soap:mustUnderstand="true">
            <eb:UserMessage>
                <eb:MessageInfo>
                    <eb:MessageId>test-message-001</eb:MessageId>
                    <eb:Timestamp>2025-10-29T10:00:00.000Z</eb:Timestamp>
                </eb:MessageInfo>
                <eb:PartyInfo>
                    <eb:From>
                        <eb:PartyId>sender</eb:PartyId>
                        <eb:Role>http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/initiator</eb:Role>
                    </eb:From>
                    <eb:To>
                        <eb:PartyId>receiver</eb:PartyId>
                        <eb:Role>http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/responder</eb:Role>
                    </eb:To>
                </eb:PartyInfo>
                <eb:CollaborationInfo>
                    <eb:Service>test-service</eb:Service>
                    <eb:Action>test-action</eb:Action>
                    <eb:ConversationId>test-conv</eb:ConversationId>
                </eb:CollaborationInfo>
            </eb:UserMessage>
        </eb:Messaging>
    </soap:Header>
    <soap:Body/>
</soap:Envelope>'

if curl -s -k -X POST "$BASE_URL/api/as4/parse" \
   -H "Content-Type: text/plain" \
   -d "$SAMPLE_MESSAGE" | grep -q "userMessage"; then
    echo "✅ Parse Message: Success"
else
    echo "❌ Parse Message: Failed"
fi

echo ""
echo "🎉 AS4 Demo API Testing Complete!"
echo "Visit $BASE_URL for more information or $BASE_URL/swagger for API documentation."