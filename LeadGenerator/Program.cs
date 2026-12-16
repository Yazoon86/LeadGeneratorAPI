using LeadGenerator.DAL;
using LeadGenerator.Models.Generics;

var builder = WebApplication.CreateBuilder(args);

// Bind to Render's dynamic PORT
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0:{port}");

// 1. Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("https://web.app", "https://pages.dev")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowFlutterWeb", policy =>
//    {
//        policy.AllowAnyOrigin()   // Or specify .WithOrigins("http://localhost:54321")
//              .AllowAnyMethod()   // Allows POST, GET, OPTIONS, etc.
//              .AllowAnyHeader();  // Allows Content-Type, Authorization, etc.
//    });
//});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Binds the "AppSettings" JSON object to your C# class schema
builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings")
);

// OPTION: AddTransient
// A new instance is created every single time it is requested.
builder.Services.AddTransient<DBConnectionXauS>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

// 2. Enable CORS middleware (MUST be placed before UseAuthorization & MapControllers)
app.Use(async (context, next) =>
{
    if (context.Request.Headers.ContainsKey("Access-Control-Request-Private-Network"))
    {
        context.Response.Headers.Append("Access-Control-Allow-Private-Network", "true");
    }
    await next();
});

app.UseCors("AllowFrontend");
//app.UseCors("AllowFlutterWeb");

app.UseAuthorization();

app.MapControllers();

app.Run();
