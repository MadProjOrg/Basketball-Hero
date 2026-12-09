using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class FreePlayScoreScript : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI ScoreText;

    public GameObject Basketball;

    public AudioSource netAudio;

    public TextMeshProUGUI TimerText;

    [Header("Score Variables")]
    public float Score;


    public float TimerTime;
    private bool spaceKeyPressedTimer;
    public bool slowModeTimer;
    private bool spacekeyPressedTimer;



    public void Start()
    {
        Score = 0;
        TimerTime = 0f;
        spaceKeyPressedTimer = false;
        slowModeTimer = false;
    }

    public void Update()
    {
        spacekeyPressedTimer = false;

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
            Score += 3;
        }
        if (Input.GetKeyDown("o"))
        {
            Score -= 15;
        }

        ScoreText.text = Score.ToString("00");
    }
    public void OnTriggerEnter2D(Collider2D triggered)
    {
        Debug.Log("Scored " + BasketballCode.ShotPoints);
        Score += BasketballCode.ShotPoints;
        ScoreText.text = Score.ToString("00");
    }
}
