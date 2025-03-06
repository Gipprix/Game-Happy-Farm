using System;
using TMPro;
using UnityEngine;


public class GameClock : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText = null;
    [SerializeField] private TextMeshProUGUI dateText = null;


    private void OnEnable()
    {
        EventHandler.AdvanceGameMinuteEvent += UpdateGameTime;
    }

    private void OnDisable()
    {
        EventHandler.AdvanceGameMinuteEvent -= UpdateGameTime;
    }

    private void UpdateGameTime(int gameYear, Season gameSeason, int gameDay, string gameDayOfWeek, int gameHour, int gameMinute, int gameSecond)
    {
        gameMinute -= (gameMinute % 10);

        var amOrPm = gameHour >= 12 ? " pm" : " am";
        string minute;


        if (gameHour >= 13)
        {
            gameHour -= 12;
        }

        if (gameMinute < 10)
        {
            minute = "0" + gameMinute;
        }
        else
        {
            minute = gameMinute.ToString();
        }

        string time = gameHour + " : " + minute + amOrPm;


        timeText.SetText(time);
        dateText.SetText(gameDayOfWeek + ". " + gameDay + ". " + DateTime.Now.Year);
    }
}