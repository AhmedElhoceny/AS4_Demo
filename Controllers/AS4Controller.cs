using AS4_Demo.Models;
using AS4_Demo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text;

namespace AS4_Demo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AS4Controller : ControllerBase
    {
        private readonly IAS4MessageBuilder _messageBuilder;
        private readonly IAS4MessageParser _messageParser;
        private readonly AS4Settings _settings;
        private readonly ILogger<AS4Controller> _logger;

        public AS4Controller(
            IAS4MessageBuilder messageBuilder,
            IAS4MessageParser messageParser,
            IConfiguration configuration,
            ILogger<AS4Controller> logger)
        {
            _messageBuilder = messageBuilder;
            _messageParser = messageParser;
            _settings = configuration.GetSection("AS4Settings").Get<AS4Settings>() ?? new AS4Settings();
            _logger = logger;
        }

        /// <summary>
        /// Send an AS4 message to a specified endpoint
        /// </summary>
        [HttpPost("send")]
        public async Task<ActionResult<AS4Response>> SendMessage([FromBody] SendMessageRequest request)
        {
            try
            {
                _logger.LogInformation("Sending AS4 message to {Endpoint}", request.ToEndpoint);

                // Validate request
                if (string.IsNullOrEmpty(request.ToPartyId) || string.IsNullOrEmpty(request.ToEndpoint))
                {
                    return BadRequest(new AS4Response
                    {
                        Success = false,
                        ErrorMessage = "ToPartyId and ToEndpoint are required"
                    });
                }

                // Send the message
                var responseContent = await _messageBuilder.SendAS4MessageAsync(request, _settings);

                // Parse response if it's an AS4 message
                AS4Message? responseMessage = null;
                if (_messageParser.IsValidAS4Message(responseContent))
                {
                    responseMessage = _messageParser.ParseAS4Message(responseContent);
                }

                var response = new AS4Response
                {
                    Success = true,
                    MessageId = Guid.NewGuid().ToString(), // The actual message ID would be from the built message
                    ResponseContent = responseContent
                };

                // Check if response contains an error
                if (responseMessage?.SignalMessage?.Error != null)
                {
                    response.Success = false;
                    response.ErrorMessage = responseMessage.SignalMessage.Error.Description;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending AS4 message");
                return StatusCode(500, new AS4Response
                {
                    Success = false,
                    ErrorMessage = $"Internal server error: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Receive AS4 messages (webhook endpoint)
        /// </summary>
        [HttpPost("receive")]
        [Consumes("application/soap+xml", "text/xml", "application/xml")]
        public async Task<IActionResult> ReceiveMessage()
        {
            try
            {
                // Read the raw content
                string soapMessage;
                using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    soapMessage = await reader.ReadToEndAsync();
                }

                _logger.LogInformation("Received AS4 message: {Message}", soapMessage);

                // Validate the message
                if (!_messageParser.IsValidAS4Message(soapMessage))
                {
                    _logger.LogWarning("Received invalid AS4 message");
                    return BadRequest("Invalid AS4 message format");
                }

                // Parse the message
                var as4Message = _messageParser.ParseAS4Message(soapMessage);

                // Process the message based on its type
                if (as4Message.UserMessage != null)
                {
                    // This is a user message - create a receipt
                    var receipt = _messageParser.CreateReceiptMessage(as4Message);
                    
                    _logger.LogInformation("Processing UserMessage with ID: {MessageId}", 
                        as4Message.UserMessage.MessageInfo.MessageId);

                    // Here you would typically:
                    // 1. Store the message in your database
                    // 2. Process any payloads
                    // 3. Trigger business logic
                    
                    // Return the receipt
                    return Content(receipt.ResponseContent ?? string.Empty, "application/soap+xml");
                }
                else if (as4Message.SignalMessage != null)
                {
                    // This is a signal message (receipt or error)
                    _logger.LogInformation("Processing SignalMessage with ID: {MessageId}", 
                        as4Message.SignalMessage.MessageInfo.MessageId);

                    if (as4Message.SignalMessage.Receipt != null)
                    {
                        _logger.LogInformation("Received receipt for message: {RefMessageId}", 
                            as4Message.MessageHeader.RefToMessageId);
                        // Handle receipt - update message status, etc.
                    }
                    else if (as4Message.SignalMessage.Error != null)
                    {
                        _logger.LogError("Received error for message: {RefMessageId}, Error: {Error}", 
                            as4Message.MessageHeader.RefToMessageId, 
                            as4Message.SignalMessage.Error.Description);
                        // Handle error - retry logic, notifications, etc.
                    }

                    // Signal messages typically don't require a response
                    return Ok();
                }

                return BadRequest("Unknown message type");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing received AS4 message");
                
                // Try to create an error response if we can parse the original message
                try
                {
                    using var reader = new StreamReader(Request.Body, Encoding.UTF8);
                    var soapMessage = await reader.ReadToEndAsync();
                    
                    if (_messageParser.IsValidAS4Message(soapMessage))
                    {
                        var originalMessage = _messageParser.ParseAS4Message(soapMessage);
                        var errorResponse = _messageParser.CreateErrorMessage(originalMessage, "EBMS:0004", "Error processing message");
                        return Content(errorResponse.ResponseContent ?? string.Empty, "application/soap+xml");
                    }
                }
                catch (Exception parseEx)
                {
                    _logger.LogError(parseEx, "Error creating error response");
                }

                return StatusCode(500, "Internal server error");
            }
        }

        /// <summary>
        /// Get current AS4 settings
        /// </summary>
        [HttpGet("settings")]
        public ActionResult<AS4Settings> GetSettings()
        {
            return Ok(_settings);
        }

        /// <summary>
        /// Build AS4 message (for testing/preview purposes)
        /// </summary>
        [HttpPost("build")]
        public ActionResult<string> BuildMessage([FromBody] SendMessageRequest request)
        {
            try
            {
                var soapMessage = _messageBuilder.BuildAS4Message(request, _settings);
                return Ok(soapMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building AS4 message");
                return StatusCode(500, $"Error building message: {ex.Message}");
            }
        }

        /// <summary>
        /// Parse AS4 message (for testing purposes)
        /// </summary>
        [HttpPost("parse")]
        [Consumes("text/plain")]
        public ActionResult<AS4Message> ParseMessage([FromBody] string soapMessage)
        {
            try
            {
                if (!_messageParser.IsValidAS4Message(soapMessage))
                {
                    return BadRequest("Invalid AS4 message format");
                }

                var as4Message = _messageParser.ParseAS4Message(soapMessage);
                return Ok(as4Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing AS4 message");
                return StatusCode(500, $"Error parsing message: {ex.Message}");
            }
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("health")]
        public ActionResult HealthCheck()
        {
            return Ok(new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Service = "AS4 Demo Service"
            });
        }
    }
}