# MockOIDCApp

This is a demonstration app that accompanies [this](https://neworbit.co.uk/blog/post/unlocking-integration-testing-with-a-fake-oidc-identity-service/?utm_source=GitHub&utm_medium=GitHubRepo&utm_campaign=MockOIDCIntegrationTests&utm_id=GeneralMarketing&utm_content=RepoReadme) blog post on the NewOrbit Blog. It is used to demonstrate how a mock OIDC service can be used to mock authentication in local development and testing.
## Running the Demo

The demo is written in C# and Typescript. To run the system:

1. Open the repo in [VSCode](https://code.visualstudio.com/)
1. Ensure that pre-requisite software is installed which can be done either by installing them locally or using [DevContainers](https://code.visualstudio.com/docs/devcontainers/containers) in VsCode
    1. [Dotnet SDK v9](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
    1. [Node 18](https://nodejs.org/en/download/current)
    1. Install recommended VSCode extensions
    1. Install the dotnet development certificate by running the following command `dotnet dev-certs https --trust`
1. Run the solution:
    1. Via VSCode by opening the MockOidcApp.AppHost/Program.cs file and using the Play button that appears in the top left corner
        - You may need to use the ".NET: Close Solution" and ".NET: Open Solution" commands in VSCode to enable this to work
    1. Via Command line from the MockOidcApp.AppHost directory: `dotnet run`
1. Navigate to http://localhost:5100
1. Use the Login and Logout button to observe how the demo application interacts with a Mock identity service and displays weather forecasts when logged in.
    - The demo is setup to have the following credentials:
        - **Username:** `admin@test.com`
        - **Password:** `Password123`

### Running integration tests

As described in the blog post there are integration tests provided, to run these:

1. Open a terminal in the MockOidcApp.SpaIntegrationTests directory
1. Run `npx playwright test`

### Running GitHub actions

A sample Github action workflow is provided to run the integration tests in Github actions. Sadly you cannot test these locally using [act](https://github.com/nektos/act) due to an issue relating to the dev container bind mount. It may work when you try it though, you can attempt to run them using these instructions:

1. Open a Terminal in the root of the Repository
1. Run `act`

