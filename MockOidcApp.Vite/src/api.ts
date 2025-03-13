import { IPublicClientApplication } from "@azure/msal-browser";

export const getWeatherForecasts = async (instance: IPublicClientApplication):Promise<{ date: string, temperatureC: number, temperatureF: number, summary: string }[]> => {
  const account = instance.getAllAccounts()[0];
  const token = await instance.acquireTokenSilent({ account, scopes: ['api://4a3a1fee-51b4-44e7-b7e7-abf380e28b60/access_as_user'] });
  const response = await fetch('/api/weatherforecast', { headers: { Authorization: `Bearer ${token.accessToken}` } });
  if (!response.ok) {
    throw new Error('Network response was not ok');
  }
  return response.json();
};