using System.ClientModel;
using IncidentCopilotService.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Database and pgvector setup
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing DefaultConnection string");

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.UseVector()));

// OpenAI + Microsoft.Extensions.AI setup
var openAiKey = builder.Configuration["OpenAiKey:ApiKey"]
    ?? throw new InvalidOperationException("Missing OpenAiKey ApiKey");
var chatModel = builder.Configuration["OpenAiKey:ChatModel"] ?? "gpt-4o-mini";
var embeddingModel = builder.Configuration["OpenAiKey:EmbeddingModel"] 
    ?? "text-embedding-3-small";
var openAiClient = new OpenAIClient(new ApiKeyCredential(openAiKey));

builder.Services.AddChatClient(
    openAiClient.GetChatClient(chatModel).AsIChatClient()
    ).UseLogging();
builder.Services.AddEmbeddingGenerator(
        openAiClient.GetEmbeddingClient(embeddingModel).AsIEmbeddingGenerator());

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();