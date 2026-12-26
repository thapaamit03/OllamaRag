using System.ClientModel;
using OllamaRag.Services;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;
using Qdrant.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

var cfg = builder.Configuration;

var openAIOptions=new OpenAIClientOptions
{
    Endpoint = new Uri(cfg["Ollama:Endpoint"] ?? throw new InvalidOperationException("Ollama:Endpoint is not configured"))
};

var key = new ApiKeyCredential("Ollama:ApiKey");

builder.Services.AddSingleton(new ChatClient(cfg["Ollama:ChatModel"] ?? throw new InvalidOperationException(), key, openAIOptions));
builder.Services.AddSingleton(new EmbeddingClient(cfg["Ollama:EmbeddingModel"] ?? throw new InvalidOperationException(),key, openAIOptions));
builder.Services.AddSingleton(new QdrantClient( cfg["Qdrant:Host"]!,int.Parse(cfg["Qdrant:Port"]!)));
builder.Services.AddScoped<IngestionService>();
builder.Services.AddScoped<RagService>();
builder.Services.AddScoped<VectorStoreService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("An unexpected error occured!.");
    }));    
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.UseDefaultFiles(new DefaultFilesOptions
{
    DefaultFileNames = ["Chat.html"]
});
app.UseStaticFiles();

app.MapControllers();
app.Run();