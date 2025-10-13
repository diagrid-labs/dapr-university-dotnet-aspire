using CommunityToolkit.Aspire.Hosting.Dapr;

var builder = DistributedApplication.CreateBuilder(args);
var app = builder.Build();

// builder.AddDaprComponent(
//     "pubsub", 
//     "pubsub.redis", 
//     new DaprComponentOptions()
//     {
//         LocalPath = "/path/to/component/file.yaml"
//     }
// );

builder.AddDaprComponent("foo", "pubsub.redis").WithMetadata("redisHost", "localhost:6379").WithMetadata("redisPassword", "");

app.Run();