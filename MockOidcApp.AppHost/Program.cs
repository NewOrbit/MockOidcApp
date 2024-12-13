var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.MockOidcApp_Api>("api")
    .WithExternalHttpEndpoints();

var vite = builder.AddNpmApp("vite", "../MockOidcApp.Vite", "dev")
    .WithReference(api)
    .WithEnvironment("BROWSER", "none")
    .WithHttpEndpoint(env: "VITE_PORT", port: 5100)
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile();

if (builder.ExecutionContext.IsPublishMode == false) {
    var viteNpmInstall = builder.AddExecutable("vite-npm-install", "npm", "../MockOidcApp.Vite", "install");

    vite.WaitForCompletion(viteNpmInstall);
}

builder.Build().Run();
