using OpenApiLinter.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Controller support
// It registers the framework services that discover controllers, bind requiest data, and format responses.
builder.Services.AddControllers();
// one service instance is shared across requests for the application’s lifetime.
builder.Services.AddSingleton<RegistrationRequestService>();

var app = builder.Build();

// Adds routes based on the controller’s routing attributes.
// automatically discovers controller classes in your application.
app.MapControllers();

// Configure the HTTP request pipeline.
// Expose OpenAPI/Swagger documents and Swagger UI in development mode
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();