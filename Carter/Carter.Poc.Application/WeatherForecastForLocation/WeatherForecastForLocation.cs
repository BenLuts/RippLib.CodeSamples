using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Carter.Poc.Application.WeatherForecastForLocation;

internal static class WeatherForecastForLocation
{
    internal sealed record Request(string Location) : IRequest<Response>;

    internal sealed record Response(int TemperatureC, int TemperatureF, string Description);

    internal sealed class Handler : IRequestHandler<Request, Response>
    {
        private static readonly string[] PossibleDescriptions =
            ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

        public Task<Response> Handle(Request request, CancellationToken cancellationToken)
        {
            var temperatureC = Random.Shared.Next(-20, 55);
            var temperatureF = 32 + (int)(temperatureC * 9.0 / 5.0);
            var summary = PossibleDescriptions[Random.Shared.Next(PossibleDescriptions.Length)];
            var description = $"The weather for {request.Location} is {summary}";

            return Task.FromResult(new Response(temperatureC, temperatureF, description));
        }
    }

    public sealed class Endpoint(ISender sender) : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/weatherforecast/{location}", Handle)
               .WithName("GetWeatherForecastForLocation")
               .WithSummary("Get weather forecast for a location")
               .WithDescription("Returns the current weather forecast including temperature in Celsius, Fahrenheit, and a short description for the given location.")
               .WithTags("WeatherForecast")
               .Produces<Response>()
               .ProducesProblem(StatusCodes.Status500InternalServerError);
        }

        private async Task<IResult> Handle(string location)
        {
            var response = await sender.Send(new Request(location));
            return Results.Ok(response);
        }
    }
}
