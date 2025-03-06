using System;
using System.Collections.Generic;
using UnityEngine;

public class WeatherManager : SingletonMonobehaviour<WeatherManager>
{
    [SerializeField] private List<WeatherData> _weatherList;

    private void Start()
    {
        var weatherRandom = GetRandomWeather();

        foreach (var weatherData in _weatherList)
        {
            weatherData.particleSystem.gameObject.SetActive(weatherRandom.weatherType == weatherData.weatherType);
        }
    }

    public WeatherData GetRandomWeather()
    {
        float totalRate = 0f;

        foreach (var weather in _weatherList)
        {
            totalRate += weather.rate;
        }

        float randomValue = UnityEngine.Random.Range(0, totalRate);
        float cumulative = 0f;

        foreach (var weather in _weatherList)
        {
            cumulative += weather.rate;
            if (randomValue <= cumulative)
            {
                return weather;
            }
        }

        return _weatherList.Count > 0 ? _weatherList[0] : null;
    }
}

[Serializable]
public class WeatherData
{
    public WeatherType weatherType;
    public ParticleSystem particleSystem;
    public float rate;
}

public enum WeatherType
{
    Rain_1 = 0,
    Rain_2,
    Wind,
    Ash,
    Snow,
}