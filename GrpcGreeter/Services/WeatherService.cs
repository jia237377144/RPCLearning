using Grpc.Core;


namespace GrpcGreeter.Services;

public class WeatherService (ILogger<GreeterService> logger) : Weather.WeatherBase
{
    public override Task<WeatherReply> GetWeather(WeatherRequest request, ServerCallContext context)
    {
        logger.LogInformation("The message is received from {City}", request.City);
        
        return Task.FromResult(new WeatherReply()
        {
            City = request.City,
            Weather = "Sunny",
            Degree = 19.5f
        });
    }

    public override async Task GetMultiDaysWeather(MultiDaysWeather request, IServerStreamWriter<WeatherReply> responseStream, ServerCallContext context)
    {
        logger.LogInformation("The message is received from {City}, Days: {Days}", request.City, request.Days);

        var writeTask = Task.Run(async () =>
        {
            for (int i = 0; i < request.Days; i++)
            {
                await responseStream.WriteAsync(new WeatherReply()
                {
                    City = request.City,
                    Weather = "Sunny",
                    Degree = Random.Shared.NextSingle() * 50f
                });
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
        });
        
        // await PerformLongRunningWorkAsync();

        await writeTask;
    }
}