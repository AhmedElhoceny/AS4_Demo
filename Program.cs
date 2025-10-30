using AS4_Demo.Services;
using AS4_Demo.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    // Allow consumption of XML content types for AS4 messages
    options.RespectBrowserAcceptHeader = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "AS4 Demo API", Version = "v1" });
    
    // Include XML comments if the file exists
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "AS4_Demo.xml");
    if (File.Exists(xmlFile))
    {
        c.IncludeXmlComments(xmlFile, true);
    }
});

// Configure AS4 settings
builder.Services.Configure<AS4Settings>(
    builder.Configuration.GetSection("AS4Settings"));

// Add AS4 services
builder.Services.AddScoped<IAS4MessageBuilder, AS4MessageBuilder>();
builder.Services.AddScoped<IAS4MessageParser, AS4MessageParser>();
builder.Services.AddHttpClient<AS4MessageBuilder>();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AS4 Demo API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

// Configure middleware to handle various content types for AS4
app.Use(async (context, next) =>
{
    // Enable buffering to allow multiple reads of the request body
    context.Request.EnableBuffering();
    await next();
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Add some basic information endpoint
app.MapGet("/", () => new
{
    Service = "AS4 Demo API",
    Version = "1.0.0",
    Description = "Simple AS4 messaging solution using ASP.NET Core",
    Endpoints = new
    {
        Send = "/api/as4/send",
        Receive = "/api/as4/receive",
        Health = "/api/as4/health",
        Settings = "/api/as4/settings",
        Build = "/api/as4/build",
        Parse = "/api/as4/parse"
    },
    Documentation = "/swagger"
});

app.Run();