var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Books_API>("books-api");

builder.AddProject<Projects.Gateway_API>("gateway-api");

builder.AddProject<Projects.Users_API>("users-api");



builder.Build().Run();