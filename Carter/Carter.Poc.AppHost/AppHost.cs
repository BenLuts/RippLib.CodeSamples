var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Carter_Poc_Api>("api");

builder.Build().Run();
