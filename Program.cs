using SubscriptionApi;
using SubscriptionApi.Data;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Dependency Injection Configuration ---

// Data (Infrastructure Layer)
// Register the concrete mock implementation against the interface (DIP).
builder.Services.AddSingleton<ISubscriptionRepository, InMemorySubscriptionRepository>();

// Other services (Swagger for API documentation)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- 2. Middleware Configuration ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- 3. Endpoint Registration (Wiring) ---
// Delegate the endpoint mapping to a separate, isolated extension class
app.MapSubscriptionEndpoints();

app.Run();