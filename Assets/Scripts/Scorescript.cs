using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class Scorescript : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI ScoreObjectiveText;

    public GameObject Basketball;

    public AudioSource netAudio;

    public TextMeshProUGUI TimerText;

    public GameObject LevelCompleteMenuTrigger;
    public GameObject LevelFailedMenuTrigger;

    public GameObject AudioSourceFF;
    private AudioSource ASFF;
    public AudioClip FF;

    [Header("Score Variables")]
    public float Score;
    public float ScoreObjective;
    private string ScoreObjectiveString;

    private string ScoreObjectiveTextText;

    private float ObjectiveSign;
    private string ObjectiveSignText;

    [Header("Fan Variables")]

    public static int FanScoreCounter = 0;

    [Header("Other Variables")]
    private float TimeLimit;
    private string TimeLimitText;

    public int WinCondition;

    private bool TempAudio;

    public float TimerTime;
    private bool spaceKeyPressedTimer;
    public bool slowModeTimer;
    public static bool WinTrue;
    private bool tempbool;

    private void Awake()
    {
        tempbool = false;
    }

    public void Start()
    {
        ASFF = AudioSourceFF.GetComponent<AudioSource>();
        TempAudio = false;
        Score = 0;
        ScoreObjective = 0;
        if (GlobalCode.LevelNumber < 5)
        {
            ScoreObjective = Random.Range(5, 15);


        }
        else if (GlobalCode.LevelNumber < 10)
        {
            ScoreObjective = Random.Range(8,22);
        }
        else if (GlobalCode.LevelNumber < 15)
        {
            ScoreObjective = Random.Range(14, 25);
        }
        else if (GlobalCode.LevelNumber < 25)
        {
            ScoreObjective = Random.Range(20, 35);
        }
        else if (GlobalCode.LevelNumber < 35)
        {
            ScoreObjective = Random.Range(30, 50);
        }
        else if (GlobalCode.LevelNumber < 50)
        {
            ScoreObjective = Random.Range(50, 100);
        }

        if (GlobalCode.LevelNumber < 15)
        {
            ObjectiveSign = Random.Range(0, 6);
        }
        else if (GlobalCode.LevelNumber < 30)
        {
            ObjectiveSign = Random.Range(0, 5);
        }
        else if (GlobalCode.LevelNumber < 30)
        {
            ObjectiveSign = Random.Range(1, 5);
        }


        ScoreObjectiveString = ScoreObjective.ToString();
        LevelFailedMenuTrigger.SetActive(false);

        if (ObjectiveSign <= 3)
        {
            ObjectiveSignText = " = ";
            TimeLimitText = " 60 ";
            TimeLimit = 60;
            WinCondition = 0;
        }
        else if (ObjectiveSign <= 5)
        {
            ObjectiveSignText = " > ";
            TimeLimitText = " 60 ";
            TimeLimit = 60;
            WinCondition = 2;
        }
        else if (ObjectiveSign == 6)
        {
            ObjectiveSignText = " < ";
            TimeLimitText = " 30 ";
            TimeLimit = 30;
            WinCondition = 1;
        }

        ScoreObjectiveTextText = "In" + TimeLimitText + "Seconds Make Score" + ObjectiveSignText;
        ScoreObjectiveText.text = ScoreObjectiveTextText + ScoreObjectiveString;

        TimerTime = 0f;
        spaceKeyPressedTimer = false;
        slowModeTimer = false;
    }

    public void Update()
    {
        if (Input.GetKey(KeyCode.LeftAlt))
            {
            if (TimerTime < TimeLimit)
            {
                TimerTime += Time.deltaTime * 15;
                Time.timeScale = 2.5f;
                if (TempAudio == false)
                {
                    ASFF.Play();
                    TempAudio = true;
                }
            }
        }
        if (Input.GetKeyUp(KeyCode.LeftAlt))
        {
            Time.timeScale = 1;
            ASFF.Stop();
            TempAudio = false;
        }

        if (BasketballCode.buzzerBeater == true)
        {
            TimerTime = TimeLimit;
        }

        if (TimerTime >= TimeLimit)
        {
            BasketballCode.buzzerBeater = true;

            if (BasketballCode.gameOver == true)
            {
                BasketballCode.FanSystem();
                Time.timeScale = 0;
                if (WinCondition == 0)
                {
                    if (Score == ScoreObjective)
                    {
                        Debug.Log("WIN");
                        WinTrue = true;
                        LevelCompleteMenuTrigger.SetActive(true);
                    }
                    else
                    {
                        Debug.Log("Lose");
                        WinTrue = false;
                        LevelFailedMenuTrigger.SetActive(true);
                    }
                }
                if (WinCondition == 1)
                {
                    if (Score < ScoreObjective)
                    {
                        Debug.Log("WIN");
                        WinTrue = true;
                        LevelCompleteMenuTrigger.SetActive(true);
                    }
                    else
                    {
                        Debug.Log("Lose");
                        WinTrue = false;
                        LevelFailedMenuTrigger.SetActive(true);
                    }
                }
                if (WinCondition == 2)
                {
                    if (Score > ScoreObjective)
                    {
                        Debug.Log("WIN");
                        WinTrue = true;
                        LevelCompleteMenuTrigger.SetActive(true);
                    }
                    else
                    {
                        Debug.Log("Lose");
                        WinTrue = false;
                        LevelFailedMenuTrigger.SetActive(true);
                    }


                    TimerTime = 0;
                }
                MenuCode.MusicAudio.GetComponent<AudioSource>().volume = 0.15f;
                if (WinTrue == true)
                {
                    if (tempbool == false)
                    {
                        tempbool = true;
                        GlobalCode.LevelNumber++;
                        LevelCode1.CroudSoundManager();
                    }
                }
                if (tempbool == false)
                {
                    tempbool = true;
                    LevelCode1.CroudSoundManager();
                }
            }
            
        }
        spaceKeyPressedTimer = false;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (spaceKeyPressedTimer == false)
            {
                if (slowModeTimer == false)
                {
                    slowModeTimer = true;
                    spaceKeyPressedTimer = true;

                }
            }

            if (spaceKeyPressedTimer == false)
            {
                if (slowModeTimer == true)
                {
                    slowModeTimer = false;
                    spaceKeyPressedTimer = true;
                }
            }
        }
        else
        {
            if (slowModeTimer == false)
            {
                TimerTime += Time.deltaTime;
                TimerText.text = TimerTime.ToString("00.00");
            }
            else
            {
                TimerTime += Time.deltaTime / 3;
                TimerText.text = TimerTime.ToString("00.00");
            }
        }
        
        if (Input.GetKeyDown("p"))
        {
            Score = ScoreObjective;
            if (ObjectiveSign <= 3)
            {
                TimerTime = 60;
                Score = ScoreObjective;
            }
            else if (ObjectiveSign >= 5)
            {
                TimerTime = 60;
                Score = ScoreObjective + 1;
            }
            else
            {
                Score = ScoreObjective - 1;
            }
        }
        if (Input.GetKeyDown("o"))
        {
            Score = ScoreObjective;
            if (ObjectiveSign <= 3)
            {
                TimerTime = 60;
                Score = ScoreObjective - 1;
            }
            else if (ObjectiveSign >= 5)
            {
                TimerTime = 60;
                Score = ScoreObjective + 1;
            }
            else
            {
                Score = -69;
            }
        }

        ScoreText.text = Score.ToString("00");
    }
    public void OnTriggerEnter2D(Collider2D triggered)
    {
        Debug.Log("Scored " + BasketballCode.ShotPoints);
        FanScoreCounter += BasketballCode.ShotPoints;
        Score += BasketballCode.ShotPoints;
        ScoreText.text = Score.ToString("00");
        GlobalCode.Money++;
    }
}
