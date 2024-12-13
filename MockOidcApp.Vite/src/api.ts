import { IPublicClientApplication } from "@azure/msal-browser";
import { getLoginRequest } from "./authConfig";

export const getWeatherForecasts = async (instance: IPublicClientApplication):Promise<{ date: string, temperatureC: number, temperatureF: number, summary: string }[]> => {
  const account = instance.getAllAccounts()[0];
  const loginRequest = await getLoginRequest();
  const token = await instance.acquireTokenSilent({ account, scopes: loginRequest.scopes });
  const response = await fetch('/api/weatherforecast', { headers: { Authorization: `Bearer ${token.accessToken}` } });
  if (!response.ok) {
    throw new Error('Network response was not ok');
  }
  return response.json();
};