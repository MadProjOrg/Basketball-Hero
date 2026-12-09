using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FreePlayMenu : MonoBehaviour
{
    public Slider FreeMusicVolumeSlider;
    public Slider FreeSFXVolumeSlider;

    public GameObject FreeMainMenu;
    public GameObject FreeOptionsMenu;

    public GameObject FreeBallAudio;
    public GameObject FreeHoopAudio;
    public GameObject FreeMusicAudio;

    public GameObject FreeMusicMuteButton;
    public GameObject FreeSFXMuteButton;

    public Sprite FreeMusicEnabled;
    public Sprite FreeMusicDisabled;

    public Sprite FreeSFXEnabled;
    public Sprite FreeSFXDisabled;

    public bool FreemenuTrue = false;

    private bool FreeMusicToggle = true;
    private bool FreeSFXToggle = true;
    private bool Freekeypeseed = false;

    public float FreeMusicVolumeSliderValue = 0.75f;
    public float FreeSFXVolumeSliderValue = 1f;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        FreeMainMenu.SetActive(false);
        FreeOptionsMenu.SetActive(false);

        FreeMusicVolumeSlider.maxValue = 1;
        FreeMusicVolumeSlider.minValue = 0;
        FreeMusicVolumeSlider.value = 1;

        FreeSFXVolumeSlider.maxValue = 1;
        FreeSFXVolumeSlider.minValue = 0;
        FreeSFXVolumeSlider.value = 1;

        FreeBallAudio.GetComponent<AudioSource>().volume = FreeSFXVolumeSliderValue;
        FreeHoopAudio.GetComponent<AudioSource>().volume = FreeSFXVolumeSliderValue;
        FreeMusicAudio.GetComponent<AudioSource>().volume = FreeMusicVolumeSliderValue;
    }

    void Update()
    {
        Freekeypeseed = false;

        if (Freekeypeseed == false)
        {
            if (FreemenuTrue == false)
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    FreemenuTrue = true;
                    Debug.Log("menu opened");
                    Freekeypeseed = true;

                    Time.timeScale = 0;
                    FreeMainMenu.SetActive(true);
                }
        }

        if (Freekeypeseed == false)
        {
            if (FreemenuTrue == true)
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    FreemenuTrue = false;
                    Debug.Log("menu closed");
                    Freekeypeseed = true;
                    FreeMainMenu.SetActive(false);
                    FreeOptionsMenu.SetActive(false);


                    Time.timeScale = 1;
                }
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
        FreeMainMenu.SetActive(false);
        FreemenuTrue = false;
    }

    public void PressedOptionsButton()
    {
        FreeMainMenu.SetActive(false);
        FreeOptionsMenu.SetActive(true);
    }

    public void PressedOptionsBack()
    {
        FreeMainMenu.SetActive(true);
        FreeOptionsMenu.SetActive(false);
    }

    public void MusicVolumeSliderChanged(float value)
    {
        FreeMusicVolumeSliderValue = FreeMusicVolumeSlider.value;
        FreeMusicAudio.GetComponent<AudioSource>().volume = FreeMusicVolumeSliderValue;
    }
    public void SFXVolumeSliderChanged(float value)
    {
        FreeSFXVolumeSliderValue = FreeSFXVolumeSlider.value;

        FreeBallAudio.GetComponent<AudioSource>().volume = FreeSFXVolumeSliderValue;
        FreeHoopAudio.GetComponent<AudioSource>().volume = FreeSFXVolumeSliderValue;
    }

    public void MusicMuteButtonClicked()
    {
        if (FreeMusicToggle == true)
        {
            FreeMusicToggle = false;
            FreeMusicMuteButton.GetComponent<Image>().overrideSprite = FreeMusicDisabled;
            FreeMusicAudio.GetComponent<AudioSource>().Pause();
        }
        else
        {
            FreeMusicToggle = true;
            FreeMusicMuteButton.GetComponent<Image>().overrideSprite = FreeMusicEnabled;
            FreeMusicAudio.GetComponent<AudioSource>().Play();
        }
    }

    public void SFXMuteButtonClicked()
    {
        if (FreeSFXToggle == true)
        {
            FreeSFXToggle = false;
            FreeSFXMuteButton.GetComponent<Image>().overrideSprite = FreeSFXEnabled;
            FreeBallAudio.GetComponent<AudioSource>().volume = 1;
            FreeHoopAudio.GetComponent<AudioSource>().volume = 1;

            FreeSFXVolumeSlider.value = 1;
        }
        else
        {
            FreeSFXToggle = true;
            FreeSFXMuteButton.GetComponent<Image>().overrideSprite = FreeSFXDisabled;
            FreeBallAudio.GetComponent<AudioSource>().volume = 0;
            FreeHoopAudio.GetComponent<AudioSource>().volume = 0;

            FreeSFXVolumeSlider.value = 0;
        }
    }
}
