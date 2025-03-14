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

if (builder.ExecutionContext.IsPublishMode == false)
{
    var clientId = Guid.NewGuid().ToString();
    var tenantId = Guid.NewGuid().ToString();
    var clientSecret = Guid.NewGuid().ToString();
    var certPassword = Guid.NewGuid().ToString();
    var certExportExe = builder.AddExecutable("cert-export-exe", "dotnet", ".", "dev-certs", "https", "-ep", "./dev-certificates/aspnetapp.pfx", "-p", certPassword, "--trust", "--verbose");

    var mockEntra = builder.AddContainer("mock-entra", "ghcr.io/soluto/oidc-server-mock")
        .WaitForCompletion(certExportExe)
        .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Password", certPassword)
        .WithEnvironment("ASPNETCORE_Kestrel__Certificates__Default__Path", "/https/aspnetapp.pfx")
        .WithBindMount("./dev-certificates", "/https")
        .WithEnvironment("ASPNETCORE_URLS", "https://+:443")
        .WithHttpsEndpoint(targetPort: 443);

    mockEntra
        .WithEnvironment("CLIENTS_CONFIGURATION_INLINE", () => System.Text.Json.JsonSerializer.Serialize(new[]
        {
            new
            {
                ClientId = clientId,
                // ClientSecrets = new[] { clientSecret },
                // Description = "Client for implicit flow",
                AllowedGrantTypes = new [] { "authorization_code" },
                RedirectUris = new [] { vite.GetEndpoint("http").Url },
                // PostLogoutRedirectUris = new [] { frontend.GetEndpoint("https").Url + "/signout-callback-oidc" },
                AllowedScopes = new [] { "openid", "profile", $"api://{clientId}/access_as_user" },
                AllowOfflineAccess = true,
                RequireClientSecret = false,
                AlwaysSendClientClaims = true,
                Claims = new [] {
                    new { Type = "aud", Value = $"api://{clientId}" },
                    new { Type = "ver", Value = $"1.0" },
                    new { Type = "tid", Value = tenantId },
                },
                ClientClaimsPrefix = string.Empty,
                AlwaysIncludeUserClaimsInIdToken = true,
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
                //     new { Type = "tid", Value = Guid.NewGuid().ToString() },
                    // new { Type = "aud", Value = $"api://{clientId}" },
                    new { Type = "scp", Value = "access_as_user"},
                }
            }
        }))
        .WithEnvironment(
                "SERVER_OPTIONS_INLINE",
                () => JsonSerializer.Serialize(new
                {
                    // Discovery = new { ShowGrantTypes = false },
                    Cors = new
                    {
                        CorsPaths = new[]
                        {
                            // $"/{tenantId}/.well-known/openid-configuration",
                            // $"/{tenantId}/connect/token",
                            $"/{tenantId}/v2.0/.well-known/openid-configuration",
                            $"/{tenantId}/v2.0/connect/token"
                        }
                    },
                    // EmitStaticAudienceClaim = true,
                    // Endpoints = new
                    // {
                    //     EnablePushedAuthorizationEndpoint = false,
                    //     EnableCheckSessionEndpoint = false,
                    //     EnableTokenRevocationEndpoint = false,
                    //     EnableIntrospectionEndpoint = false,
                    //     EnableBackchannelAuthenticationEndpoint = false
                    // },
                    // UserInteraction = new { PromptValuesSupported = Array.Empty<object>() }
                    // IssuerUri = $"{mockEntra.GetEndpoint("https").Url}/",
                    EmitScopesAsSpaceDelimitedStringInJwt = true,
                }))
        .WithEnvironment("OVERRIDE_STANDARD_IDENTITY_RESOURCES", "true")
        .WithEnvironment(
                "IDENTITY_RESOURCES_INLINE",
                () => JsonSerializer.Serialize(new[]
                {
                    new { Name = "openid", ClaimTypes = new[] { "sub" } },
                    new { Name = "profile", ClaimTypes = new[] { "name" } }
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
                            "tid",
                            "name",
                            // "oid",
                            // "email",
                            "scp"
                        }
                    }
                }))
        .WithEnvironment("ASPNET_SERVICES_OPTIONS_INLINE", System.Text.Json.JsonSerializer.Serialize(new { BasePath = $"/{tenantId}/v2.0" }))
        // .WithEnvironment("ASPNET_SERVICES_OPTIONS_INLINE", System.Text.Json.JsonSerializer.Serialize(new { BasePath = $"/{tenantId}" }))
        .WithEnvironment("SERVER_CORS_ALLOWED_ORIGINS_INLINE", () => JsonSerializer.Serialize(new [] { vite.GetEndpoint("http").Url }));

    api
        .WithEnvironment("AzureAd__Instance", mockEntra.GetEndpoint("https"))
        .WithEnvironment("AzureAd__ClientId", clientId)
        .WithEnvironment("AzureAd__TenantId", tenantId)
        // .WithEnvironment("AzureAd__SaveTokens", "true")
        ;

    vite.WaitFor(mockEntra);
}

builder.Build().Run();
