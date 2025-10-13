using CommunityToolkit.Aspire.Hosting.Dapr;

var builder = DistributedApplication.CreateBuilder(args);
var app = builder.Build();

builder.AddDaprComponent(
    "pubsub", 
    "pubsub.redis", 
    new DaprComponentOptions()
    {
        LocalPath = "/path/to/component/file.yaml"
    }
);

app.Run();