using Grpc.Core;
using Grpc.Net.Client;
using GrpcGreeter;

async Task CallGreet () {
    using var channel = GrpcChannel.ForAddress("https://localhost:7140");
    var client = new Greeter.GreeterClient(channel);

    var reply = await client.SayHelloAsync(new HelloRequest { Name = "GreeterClient" });
    Console.WriteLine("Greeting: " + reply.Message);

    Console.WriteLine("Shutting down");
    Console.WriteLine("Press any key to exit...");
}

async Task CallWeather()
{
    using var channel = GrpcChannel.ForAddress("https://localhost:7140");
    var client = new Weather.WeatherClient(channel);
    var reply =   client.GetMultiDaysWeather(new MultiDaysWeather() { City = "Beijing" , Days = 5});

    while (await reply.ResponseStream.MoveNext(CancellationToken.None))
    {
        var result = reply.ResponseStream.Current;
        Console.WriteLine($"City: {result.City}, Weather: {result.Weather}, Degree: {result.Degree}");
    }

    Console.WriteLine("Shutting down");
    Console.WriteLine("Press any key to exit...");
}

async Task CallWeatherForResponseStream()
{
    using var channel = GrpcChannel.ForAddress("https://localhost:7140");
    var client = new Weather.WeatherClient(channel);
    using var call =   client.GetMultiDaysWeather(new MultiDaysWeather() { City = "Beijing" , Days = 5});
    await foreach (var result in call.ResponseStream.ReadAllAsync())
    {
        Console.WriteLine($"City: {result.City}, Weather: {result.Weather}, Degree: {result.Degree}");
    }

    Console.WriteLine("Shutting down");
    Console.WriteLine("Press any key to exit...");
}



await CallWeatherForResponseStream();

Console.ReadKey();