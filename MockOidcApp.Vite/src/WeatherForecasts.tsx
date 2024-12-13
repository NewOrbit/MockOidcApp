import { useQuery } from '@tanstack/react-query'
import './App.css'
import { getWeatherForecasts, getProfile } from './api'

function WeatherForecasts() {
  const profile = useQuery({ queryKey: ['profile'], queryFn: getProfile });
  const weatherForecasts = useQuery({ queryKey: ['weatherForecasts'], queryFn: getWeatherForecasts, enabled: profile.data?.isAuthenticated });

  if (profile.data?.isAuthenticated === false) {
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
