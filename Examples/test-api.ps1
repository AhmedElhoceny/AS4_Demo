# PowerShell Script to Test AS4 Demo API

$baseUrl = "http://localhost:5010"

Write-Host "Testing AS4 Demo API..." -ForegroundColor Green

# Test 1: Health Check
Write-Host "`n1. Testing Health Check..." -ForegroundColor Yellow
try {
    $healthResponse = Invoke-RestMethod -Uri "$baseUrl/api/as4/health" -Method Get
    Write-Host "✅ Health Check: $($healthResponse.Status)" -ForegroundColor Green
} catch {
    Write-Host "❌ Health Check Failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 2: Get Settings
Write-Host "`n2. Testing Get Settings..." -ForegroundColor Yellow
try {
    $settings = Invoke-RestMethod -Uri "$baseUrl/api/as4/settings" -Method Get
    Write-Host "✅ Settings Retrieved: PartyId = $($settings.PartyId)" -ForegroundColor Green
} catch {
    Write-Host "❌ Get Settings Failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 3: Build AS4 Message
Write-Host "`n3. Testing Build AS4 Message..." -ForegroundColor Yellow
$buildRequest = @{
    toPartyId = "test-party"
    toEndpoint = "https://httpbin.org/post"
    service = "test-service"
    action = "test-action"
    conversationId = "test-conv-001"
    payloads = @(
        @{
            contentId = "test-doc"
            mimeType = "text/plain"
            content = [Convert]::ToBase64String([System.Text.Encoding]::UTF8.GetBytes("Hello AS4 World!"))
            filename = "test.txt"
        }
    )
    properties = @(
        @{
            name = "testProperty"
            value = "testValue"
        }
    )
}

try {
    $buildResponse = Invoke-RestMethod -Uri "$baseUrl/api/as4/build" -Method Post -Body ($buildRequest | ConvertTo-Json -Depth 10) -ContentType "application/json"
    Write-Host "✅ AS4 Message Built Successfully" -ForegroundColor Green
    Write-Host "Message preview (first 200 chars): $($buildResponse.Substring(0, [Math]::Min(200, $buildResponse.Length)))..." -ForegroundColor Cyan
} catch {
    Write-Host "❌ Build Message Failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 4: Send AS4 Message (to httpbin.org for testing)
Write-Host "`n4. Testing Send AS4 Message..." -ForegroundColor Yellow
try {
    $sendResponse = Invoke-RestMethod -Uri "$baseUrl/api/as4/send" -Method Post -Body ($buildRequest | ConvertTo-Json -Depth 10) -ContentType "application/json"
    Write-Host "✅ AS4 Message Sent Successfully" -ForegroundColor Green
    Write-Host "Message ID: $($sendResponse.messageId)" -ForegroundColor Cyan
    Write-Host "Success: $($sendResponse.success)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ Send Message Failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 5: Parse AS4 Message
Write-Host "`n5. Testing Parse AS4 Message..." -ForegroundColor Yellow
$sampleMessage = @'
<?xml version="1.0"?>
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
</soap:Envelope>
'@

try {
    $parseResponse = Invoke-RestMethod -Uri "$baseUrl/api/as4/parse" -Method Post -Body $sampleMessage -ContentType "text/plain"
    Write-Host "✅ AS4 Message Parsed Successfully" -ForegroundColor Green
    Write-Host "Message ID: $($parseResponse.userMessage.messageInfo.messageId)" -ForegroundColor Cyan
    Write-Host "Service: $($parseResponse.userMessage.collaborationInfo.service)" -ForegroundColor Cyan
    Write-Host "Action: $($parseResponse.userMessage.collaborationInfo.action)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ Parse Message Failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n🎉 AS4 Demo API Testing Complete!" -ForegroundColor Green
Write-Host "Visit $baseUrl for more information or $baseUrl/swagger for API documentation." -ForegroundColor Cyan