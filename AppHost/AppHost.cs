var builder = DistributedApplication.CreateBuilder(args);

// Start the .NET API using its existing HTTP launch profile.
var api = builder
    .AddDotnetProject(
        "api",
        "../backend/FoodOptimizer.Api/FoodOptimizer.Api.csproj",
        options =>
        {
            options.LaunchProfileName = "http";
        })
    .WithExternalHttpEndpoints();

// Start the Angular frontend using npm start.
var frontend = builder
    .AddViteApp("frontend", "../frontend/food-optimizer-ui")
    .WithRunScript("start")
    .WithExternalHttpEndpoints();

builder.Build().Run();