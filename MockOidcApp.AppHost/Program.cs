var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.MockOidcApp_Api>("api")
    .WithExternalHttpEndpoints();

builder.AddNpmApp("vite", "../MockOidcApp.Vite", "dev")
    .WithReference(api)
    .WithEnvironment("BROWSER", "none")
    .WithHttpEndpoint(env: "VITE_PORT", port: 5100)
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile();

builder.Build().Run();
