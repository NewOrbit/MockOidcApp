import { Configuration } from '@azure/msal-browser';

 /**
 * Configuration object to be passed to MSAL instance on creation.
 * For a full list of MSAL.js configuration parameters, visit:
 * https://github.com/AzureAD/microsoft-authentication-library-for-js/blob/dev/lib/msal-browser/docs/configuration.md
 */

 export const getMsalConfig = async (): Promise<Configuration> => {
    const settingsResponse = await fetch('/api/settings');
    const settings = await settingsResponse.json();
    return ({
        auth: {
            clientId: settings.auth.clientId,
            authority: settings.auth.authority,
            knownAuthorities: [settings.auth.authority],
            redirectUri: window.location.origin,
            postLogoutRedirectUri: '/',
        },
    });
};

 /**
 * Scopes you add here will be prompted for user consent during sign-in.
 * By default, MSAL.js will add OIDC scopes (openid, profile, email) to any login request.
 * For more information about OIDC scopes, visit:
 * https://docs.microsoft.com/en-us/azure/active-directory/develop/v2-permissions-and-consent#openid-connect-scopes
 */
 export const getLoginRequest = async () => {
    const settingsResponse = await fetch('/api/settings');
    const settings = await settingsResponse.json();
    return {
        scopes: settings.auth.scopes,
    };
};
