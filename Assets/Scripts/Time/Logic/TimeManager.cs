using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private int gameSecond, gameMinute, gameHour, gameDay, gameMonth, gameYear;
    private Season gamesSeason = Season.Autumn;
    
    private int monthInseason = 3;

    public bool gameClockPause;

    private float tikTiem;

    private void Awake()
    {
        NewGameTime();
    }

    private void Start()
    {
        EventHandler.CallGameDateEvent(gameHour, gameDay, gameMonth, gameYear, gamesSeason);
        EventHandler.CallGameMinuteEvent(gameMinute, gameHour);
    }

    private void Update()
    {
        if (!gameClockPause)
        {
            tikTiem += Time.deltaTime;
            if (tikTiem > Settings.secondThreshold)
            {
                tikTiem -= Settings.secondThreshold;
                UpdateGameTime();
            }
        }
        if (Input.GetKey(KeyCode.T))
        {
            UpdateGameTime();
        }
    }
    

    private void NewGameTime()
    {
        gameSecond = 0;
        gameMinute = 0;
        gameHour = 7;
        gameDay = 1;
        gameMonth = 1;
        gameYear = 2022;
        gamesSeason = Season.Spring;
    }

    private void UpdateGameTime()
    {
        gameSecond += 1;
        if (gameSecond > Settings.secondHold)
        {
            gameMinute += 1;
            gameSecond = 0;
            
            if (gameMinute > Settings.minuteHold)
            {
                gameHour += 1;
                gameMinute = 0;

                if (gameHour > Settings.hourHold)
                {
                    gameDay += 1;
                    gameHour = 0;
                    
                    if (gameDay > Settings.dayHold)
                    {
                        gameMonth += 1;
                        gameDay = 1;

                        if (gameMonth > 12)
                            gameMonth = 1;

                        monthInseason -= 1;
                        if (monthInseason == 0)
                        {
                            monthInseason = 3;
                            
                            int seasonNumber = (int)gamesSeason;
                            seasonNumber += 1;
                            
                            if (seasonNumber > Settings.sceondHold)
                            {
                                seasonNumber = 0;
                                gameYear += 1;
                            }
                            
                            gamesSeason = (Season)seasonNumber;

                            if (gameYear > 9999)
                            {
                                gameYear = 2022;
                            }
                        }
                    }
                }
                EventHandler.CallGameDateEvent(gameHour, gameMinute, gameMonth, gameYear, gamesSeason);
            }
            EventHandler.CallGameMinuteEvent(gameMinute, gameHour);
        }
        // Debug.Log("second:" + gameSecond + "minute:" + gameMinute);
    }
}
