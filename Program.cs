
using ContosoPizza.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<PizzaService>();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTP only: do not redirect requests to HTTPS
app.UseAuthorization();

app.MapControllers();

app.Run();
