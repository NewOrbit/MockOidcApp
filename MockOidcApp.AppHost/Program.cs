using System.Text.Json;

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

    var clientId = Guid.NewGuid().ToString();
    var tenantId = Guid.NewGuid().ToString();
    var certPassword = Guid.NewGuid().ToString();
    var certExportExe = builder.AddExecutable("cert-export-exe", "dotnet", ".", "dev-certs", "https", "-ep", "./dev-certificates/aspnetapp.pfx", "-p", certPassword, "--trust", "--verbose");

    var mockEntra = builder.AddContainer("mock-entra", "ghcr.io/soluto/oidc-server-mock", "0.11.0")
        .WaitForCompletion(certExportExe)
        .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", certPassword)
        .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/aspnetapp.pfx")
        .WithBindMount("./dev-certificates", "/https")
        .WithEnvironment("ASPNETCORE_URLS", "https://+:443")
        .WithHttpsEndpoint(targetPort: 443);

    mockEntra
        .WithEnvironment("ASPNET_SERVICES_OPTIONS_INLINE", System.Text.Json.JsonSerializer.Serialize(new { BasePath = $"/{tenantId}/v2.0" }))
        .WithEnvironment(
            "CLIENTS_CONFIGURATION_INLINE",
            () => System.Text.Json.JsonSerializer.Serialize(new[]
        {
            new
            {
                ClientId = clientId,
                ClientName = "Sample App",
                AllowedGrantTypes = new [] { "authorization_code" },
                RedirectUris = new [] { vite.GetEndpoint("http").Url },
                PostLogoutRedirectUris = new [] { vite.GetEndpoint("http").Url },
                AllowedScopes = new [] { "openid", "profile", $"api://{clientId}/access_as_user" },
                AllowOfflineAccess = true,
                RequireClientSecret = false,
                AlwaysSendClientClaims = true,
                Claims = new [] {
                    new { Type = "aud", Value = $"api://{clientId}" },
                    new { Type = "ver", Value = $"1.0" },
                },
                ClientClaimsPrefix = string.Empty,
                AlwaysIncludeUserClaimsInIdToken = true
            }
        }))
        .WithEnvironment("USERS_CONFIGURATION_INLINE", () => System.Text.Json.JsonSerializer.Serialize(new[]
        {
            new
            {
                SubjectId = "1",
                Username = "admin@test.com",
                Password = "Password123",
                Claims = new []
                {
                    new { Type = "name", Value = "Frank Gardner" },
                    new { Type = "scp", Value = "access_as_user"},
                }
            }
        }))
        .WithEnvironment(
                "SERVER_OPTIONS_INLINE",
                () => JsonSerializer.Serialize(new
                {
                    Cors = new
                    {
                        CorsPaths = new[]
                        {
                            $"/{tenantId}/v2.0/.well-known/openid-configuration",
                            $"/{tenantId}/v2.0/connect/token"
                        }
                    },
                }))
        .WithEnvironment(
                "API_SCOPES_INLINE",
                () => JsonSerializer.Serialize(new[]
                {
                    new
                    {
                        Name = $"api://{clientId}/access_as_user",
                        UserClaims = new[]
                        {
                            "scp"
                        }
                    }
                }));

    api
        .WithEnvironment("AzureAd__Instance", mockEntra.GetEndpoint("https"))
        .WithEnvironment("AzureAd__ClientId", clientId)
        .WithEnvironment("AzureAd__TenantId", tenantId);
}

builder.Build().Run();
