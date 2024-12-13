import { useQuery } from '@tanstack/react-query'
import './App.css'
import { getWeatherForecasts } from './api'
import { useMsal } from '@azure/msal-react';

function WeatherForecasts() {
  const { instance } = useMsal();
  const account = instance.getActiveAccount();
  const weatherForecasts = useQuery({ queryKey: ['weatherForecasts'], queryFn: () => getWeatherForecasts(instance), enabled: account !== null });

  if (account === null) {
    return <p>You are not authenticated.</p>;
  }

  return (
    <>
      <h2>Weather Forecasts</h2>
      <div className='row'>
        {weatherForecasts.data?.map((forecast) => <div className="card" key={forecast.date}><h3>{forecast.date}</h3><p>{forecast.summary} ({forecast.temperatureC}°C)</p></div>)}
      </div>
    </>
  );
}

export default WeatherForecasts
