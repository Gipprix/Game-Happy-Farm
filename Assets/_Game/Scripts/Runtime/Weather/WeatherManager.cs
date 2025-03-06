using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class WeatherManager : SingletonMonobehaviour<WeatherManager>
{
    [SerializeField] private List<WeatherData> _weatherList;
    [SerializeField] private int _delay;

    private void Start()
    {
        RandomWeatherByCycles().Forget();
    }

    private async UniTaskVoid RandomWeatherByCycles()
    {
        var weatherRandom = GetRandomWeather();

        foreach (var weatherData in _weatherList)
        {
            var isWeatherRandom = weatherRandom.weatherType == weatherData.weatherType;
            weatherData.particleSystem.gameObject.SetActive(isWeatherRandom);
        }

        await UniTask.Delay(_delay);

        RandomWeatherByCycles().Forget();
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