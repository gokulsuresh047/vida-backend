
using MSK_backend.Data;
using MSK_backend.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// CORS for Angular dev
const string AllowNg = "_allowNg";
builder.Services.AddCors(o => o.AddPolicy(AllowNg, p =>
    p.WithOrigins("http://localhost:4200")
     .AllowAnyHeader()
     .AllowAnyMethod()
     .AllowCredentials()
));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// In-memory data
builder.Services.AddSingleton<DataStore>();

var app = builder.Build();

app.UseCors(AllowNg);
app.UseSwagger();
app.UseSwaggerUI();

// Seed sample data
app.Services.GetRequiredService<DataStore>().Seed();

// Minimal API endpoints
app.MapApiEndpoints();

app.Run();
