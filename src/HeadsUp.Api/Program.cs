using HeadsUp.Api.Endpoints;
using HeadsUp.ClickUp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddClickUp(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "HeadsUp API"));
}

app.MapGroup("/api/family")
    .MapFamilyEndpoints()
    .WithTags("Family");

app.Run();
