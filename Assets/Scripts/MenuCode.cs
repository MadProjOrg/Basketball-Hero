using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuCode : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject MainMenu;

    [Header("Options Menu")]
    public Slider MusicVolumeSlider;
    public Slider SFXVolumeSlider;

    public GameObject OptionsMenu;

    public GameObject BallAudio;
    public GameObject HoopAudio;
    public GameObject MusicAudioTemp;
    public static GameObject MusicAudio;

    public GameObject MusicMuteButton;
    public GameObject SFXMuteButton;

    public Sprite MusicEnabled;
    public Sprite MusicDisabled;

    public Sprite SFXEnabled;
    public Sprite SFXDisabled;

    [Header("Level End")]
    public GameObject LevelCompleteMenu;

    public GameObject FansGained;
    public GameObject TotalFansWin;
    public TextMeshProUGUI FansGainedText;
    public TextMeshProUGUI TotalFansWinText;

    public GameObject FansLost;
    public GameObject TotalFansLose;
    public TextMeshProUGUI FansLostText;
    public TextMeshProUGUI TotalFansLoseText;

    public TextMeshProUGUI MoneyWinCounter;
    public TextMeshProUGUI MoneyLossCounter;

    [Header("Menu Display")]
    public TextMeshProUGUI FanTextMenu;
    public TextMeshProUGUI MoneyTextMenu;

    [Header("Other & Bools")]
    public bool menuTrue = false;

    private bool MusicToggle = true;
    private bool SFXToggle = true;
    private bool keypeseed = false;
    private bool lossbool = false;

    public float MusicVolumeSliderValue = 0.75f;
    public float SFXVolumeSliderValue = 1f;

    private void Awake()
    {
        Time.timeScale = 1f;
        FanTextMenu.text = "Fans: " + GlobalCode.Fans;
        MoneyTextMenu.text = "Money: " + GlobalCode.Money;
    }

    private void Start()
    {

        MusicAudio = MusicAudioTemp;
        MainMenu.SetActive(false);
        OptionsMenu.SetActive(false);
        LevelCompleteMenu.SetActive(false);

        MusicVolumeSlider.maxValue = 1;
        MusicVolumeSlider.minValue = 0;
        MusicVolumeSlider.value = 1;
        
        SFXVolumeSlider.maxValue = 1;
        SFXVolumeSlider.minValue = 0;
        SFXVolumeSlider.value = 1;

        BallAudio.GetComponent<AudioSource>().volume = SFXVolumeSliderValue;
        HoopAudio.GetComponent<AudioSource>().volume = SFXVolumeSliderValue;
        MusicAudio.GetComponent<AudioSource>().volume = MusicVolumeSliderValue;

        FansGainedText = FansGained.GetComponent<TextMeshProUGUI>();
        TotalFansWinText = TotalFansWin.GetComponent<TextMeshProUGUI>();
        FansLostText = FansLost.GetComponent<TextMeshProUGUI>();
        TotalFansLoseText = TotalFansLose.GetComponent<TextMeshProUGUI>(); 
    }

    void Update()
    {
        keypeseed = false;

        if (keypeseed == false)
        {
            MenuManager();
            MoneyTextMenu.text = "$" + GlobalCode.Money.ToString("0.00");
        }

        if (BasketballCode.gameOver == true)
        {
            if (Scorescript.WinTrue == true)
            {
                DisplayWinFan();
            }
            else
            {
                DisplayLoseFan();
            }
        }
    }

    private void MenuManager()
    {
        //menu open
        if (menuTrue == false)
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                menuTrue = true;
                keypeseed = true;

                Time.timeScale = 0;
                MainMenu.SetActive(true);

            }
            
        // menu closed
        else if (menuTrue == true)
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                menuTrue = false;
                keypeseed = true;
                MainMenu.SetActive(false);
                OptionsMenu.SetActive(false);



                Time.timeScale = 1;
            }
        
    }

    public void PressedTitleButton()
    {
        SceneManager.LoadScene("Title Scene");
        Debug.Log("TitleButtonPressed");
        Time.timeScale = 1;
    }

    public void PressedResumeButton()
    {
        Time.timeScale = 1;
        MainMenu.SetActive(false);
        menuTrue = false;
    }

    public void PressedOptionsButton()
    {
        MainMenu.SetActive(false);
        OptionsMenu.SetActive(true);
    }

    public void PressedOptionsBack()
    {
        MainMenu.SetActive(true);
        OptionsMenu.SetActive(false);
    }

    public void MusicVolumeSliderChanged(float value)
    {
        MusicVolumeSliderValue = MusicVolumeSlider.value;
        MusicAudio.GetComponent<AudioSource>().volume = MusicVolumeSliderValue;
    }
    public void SFXVolumeSliderChanged(float value)
    {
        SFXVolumeSliderValue = SFXVolumeSlider.value;

        BallAudio.GetComponent<AudioSource>().volume = SFXVolumeSliderValue;
        HoopAudio.GetComponent<AudioSource>().volume = SFXVolumeSliderValue;
    }

    public void MusicMuteButtonClicked()
    {
        if (MusicToggle == true)
        {
            MusicToggle = false;
            MusicMuteButton.GetComponent<Image>().overrideSprite = MusicDisabled;
            MusicAudio.GetComponent<AudioSource>().Pause();
        }
        else
        {
            MusicToggle = true;
            MusicMuteButton.GetComponent<Image>().overrideSprite = MusicEnabled;
            MusicAudio.GetComponent<AudioSource>().Play();
        }
    }

    public void SFXMuteButtonClicked()
    {
        if (SFXToggle == true)
        {
            SFXToggle = false;
            SFXMuteButton.GetComponent<Image>().overrideSprite = SFXEnabled;
            BallAudio.GetComponent<AudioSource>().volume = 1;
            HoopAudio.GetComponent<AudioSource>().volume = 1;

            SFXVolumeSlider.value = 1;
        }
        else
        {
            SFXToggle = true;
            SFXMuteButton.GetComponent<Image>().overrideSprite = SFXDisabled;
            BallAudio.GetComponent<AudioSource>().volume = 0;
            HoopAudio.GetComponent<AudioSource>().volume = 0;

            SFXVolumeSlider.value = 0;
        }
    }
    private void DisplayWinFan()
    {
        if (GlobalCode.LevelNumber == 2)
        {
            FansGainedText.text = "Fans Gained: 0 Fans";
            TotalFansWinText.text = "Total Fans: 1 Fans";
        }
        else 
        {
            FansGainedText.text = "Fans Gained: " + BasketballCode.FansTemp + " Fans";
            TotalFansWinText.text = "Total Fans: " + GlobalCode.Fans + " Fans";
        }

        MoneyWinCounter.text = "$" + GlobalCode.Money.ToString("0.00");
            
    }
    public void DisplayLoseFan()
    {
        if (lossbool == false)
        {
            FansLostText.text = "Fans Lost: " + BasketballCode.FansTemp + " Fans";
            TotalFansLoseText.text = "Total Fans: " + GlobalCode.Fans + " Fans";
            if (GlobalCode.Fans >= 0)
            {
                BasketballCode.FansTemp = 0;
                GlobalCode.Fans = 1;
                FansLostText.text = "Fans Lost: All but 1";
                TotalFansLoseText.text = "Total Fans: Your Mom";

            }

            GlobalCode.Money -= GlobalCode.LevelNumber + Random.Range(0.143f, 5.865f);
            GlobalCode.Money -= Random.Range(0.143f, 2.865f);
            MoneyLossCounter.text = "$" + GlobalCode.Money.ToString("0.00");
            lossbool = true;
        }
    }

}
