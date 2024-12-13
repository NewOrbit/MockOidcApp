# MockOIDCApp

This is a demonstration app that accompanies [this](https://neworbit.co.uk/mock-entra/) blog post on the NewOrbit Blog. It is used to demonstrate how a mock OIDC service can be used to mock authentication in local development and testing.

## Running the Demo

The demo is written in C# and Typescript. To run the system:

1. Open the repo in [VSCode](https://code.visualstudio.com/)
1. Ensure that pre-requisite software is installed which can be done either by installing them locally or using [DevContainers](https://code.visualstudio.com/docs/devcontainers/containers) in VsCode
    1. [Dotnet SDK v9](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
    1. [Node 18](https://nodejs.org/en/download/current)
    1. Install recommended VSCode extensions
    1. Install the dotnet development certificate by running the following command `dotnet dev-certs https --trust`
1. Set up an Entra tenant and app registration for use by this Demo - (https://github.com/Azure-Samples/active-directory-dotnet-native-aspnetcore-v2/tree/master/1.%20Desktop%20app%20calls%20Web%20API#pre-requisites)
    1. Ensure you have access to an Microsoft Entra Tenant. For more information on how to get a Microsoft Entra tenant, see [How to get a Microsoft Entra tenant](https://azure.microsoft.com/documentation/articles/active-directory-howto-tenant/)
    1. [Register the sample application with your Entra tenant](https://github.com/Azure-Samples/active-directory-dotnet-native-aspnetcore-v2/tree/master/1.%20Desktop%20app%20calls%20Web%20API#step-2--register-the-sample-application-with-your-microsoft-entra-tenant)
        - Make a note of the TenantId and ClientId from your app registration
    1. Create a new json file and add following content:
    ```json
    {
        "AzureAd": {
            "Instance": "https://login.microsoftonline.com",
            "ClientId": "<TenantId from previous step>",
            "TenantId": "<ClientId from previous step>"
        }
    }
    ```
    Save this file at either :
    - `~/.microsoft/usersecrets/5998d696-d9d8-48ef-b1ce-a783155ec3e4/secrets.json` on a linux/macOS system
    - `%APPDATA%\Microsoft\UserSecrets\5998d696-d9d8-48ef-b1ce-a783155ec3e4\secrets.json` on a windows system
1. Run the solution:
    1. Via VSCode by opening the MockOidcApp.AppHost/Program.cs file and using the Play button that appears in the top left corner
        - You may need to use the ".NET: Close Solution" and ".NET: Open Solution" commands in VSCode to enable this to work
    1. Via Command line from the MockOidcApp.AppHost directory: `dotnet run`
1. Navigate to http://localhost:5100
1. Use the Login and Logout button to observe how the demo application interacts with Entra and displays weather forecasts when logged in.

### Running integration tests

As described in the blog post there are integration tests provided, to run these:

1. Open a terminal in the MockOidcApp.SpaIntegrationTests directory
1. Run `npx playwright test`

### Running GitHub actions

A sample Github action workflow is provided to run the integration tests in Github actions. You can test these locally using [act](https://github.com/nektos/act):

1. Open a Terminal in the root of the Repository
1. Run `act`

At present one of the tests fail and therefore this workflow run will report itself failing.