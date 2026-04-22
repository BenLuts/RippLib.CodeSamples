using Carter;
using Carter.Poc.Application;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddApplication();

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapOpenApi();
app.MapScalarApiReference();
app.MapCarter();

if (app.Environment.IsDevelopment())
    app.MapGet("/", () => Results.Redirect("/scalar/v1")).ExcludeFromDescription();

await app.RunAsync();
