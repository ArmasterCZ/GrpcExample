using ProtoNamespace;
using Grpc.Core;

namespace GrpcService1Example.Services
{
    public class GreeterService : Greeter.GreeterBase
    {
        private readonly ILogger<GreeterService> _logger;
        public GreeterService(ILogger<GreeterService> logger)
        {
            _logger = logger;
        }

        public override Task<HelloReply> GetHelloModel(HelloRequest request, ServerCallContext context)
        {
            Console.WriteLine("Working GetHelloModel");
            return Task.FromResult(new HelloReply
            {
                Message = "Welcome " + request.Name,
                Valid = request.Valid
            });
        }

        public override async Task<HelloReply> GetHelloStrIn(IAsyncStreamReader<HelloRequest> requestStream, ServerCallContext context)
        {
            Console.WriteLine("Working GetHelloNoStrem");
            await requestStream.MoveNext();
            var cur = requestStream.Current;
            return new HelloReply() { Message = cur?.Name ?? "", Valid = cur?.Valid ?? false };
        }

        public override async Task GetHelloStrInOut(IAsyncStreamReader<HelloRequest> requestStream, IServerStreamWriter<HelloReply> responseStream, ServerCallContext context)
        {
            Console.WriteLine("Working GetHelloStrInOut");
            await Parallel.ForEachAsync(requestStream.ReadAllAsync(), async (request, _) =>
            {
                await responseStream.WriteAsync(new HelloReply() { Message = request.Name }); 
            });
        }
    }
}
