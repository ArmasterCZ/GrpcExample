using ProtoNamespace;
using Grpc.Core;
using Grpc.Net.Client;


Console.WriteLine("Client, started.");

GrpcChannel channel = GrpcChannel.ForAddress("https://localhost:7011");
var client = new Greeter.GreeterClient(channel);

Console.WriteLine("Calling GetHelloModel.");
var response = await client.GetHelloModelAsync(new HelloRequest() { Name = "GetHelloModel", Valid = false});
Console.WriteLine(response.Message);

Console.WriteLine("Calling GetHelloStrIn.");
await CallGetHelloStrIn(channel);
Console.WriteLine(response.Message);

static async Task CallGetHelloStrIn(GrpcChannel channel)
{
    var client = new Greeter.GreeterClient(channel);
    var str1 = client.GetHelloStrIn();

    for (int i = 0; i <= 2; i++)
    {
        await str1.RequestStream.WriteAsync(new HelloRequest() { Name = $"input {i}", Valid = true });
    }

    var response = await str1.ResponseAsync;
    Console.WriteLine(response.Message);
}

Console.WriteLine("Calling GetHelloStrInOut.");
var task1 = CallGetHelloStrInOut(channel);
var task2 = CallGetHelloStrInOut(channel);

static Task CallGetHelloStrInOut(GrpcChannel channel)
{
    var client = new Greeter.GreeterClient(channel);
    var str1 = client.GetHelloStrInOut();

    var task1 = Task.Run(async () =>
    {
        for (int i = 0; i <= 5000; i++)
        {
            await str1.RequestStream.WriteAsync(new HelloRequest() { Name = "input" + i, Valid = true });
        }
    });

    var task2 = Task.Run(async () =>
    {
        await foreach (var response in str1.ResponseStream.ReadAllAsync())
        {
            Console.WriteLine(response.Message);
        }
    });
    return Task.WhenAll(task1, task2);
}

await Task.WhenAll(task1, task2);

Console.ReadLine();
