export const getWeatherForecasts = async ():Promise<{ date: string, temperatureC: number, temperatureF: number, summary: string }[]> => {
  const response = await fetch('/api/weatherforecast');
  if (!response.ok) {
    throw new Error('Network response was not ok');
  }
  return response.json();
};

export const getProfile = async ():Promise<{ name: string, isAuthenticated: boolean }> => {
  const response = await fetch('/api/profile');
  if (!response.ok) {
    throw new Error('Network response was not ok');
  }
  return response.json();
};

export const getLogin = async ():Promise<void> => {
  const response = await fetch('/api/login');
  if (!response.ok) {
    throw new Error('Network response was not ok');
  }
};

export const getLogout = async ():Promise<void> => {
  const response = await fetch('/api/logout');
  if (!response.ok) {
    throw new Error('Network response was not ok');
  }
};