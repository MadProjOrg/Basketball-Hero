using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleCode : MonoBehaviour
{

    public Sprite MusicEnabledTitle;
    public Sprite MusicDisabledTitle;

    public GameObject MuteMusicButtonTitle;
    public GameObject TitleMusic;

    public GameObject TutorialPannel;

    public bool MusicMuted;
    public bool TutorialOpened = false;

    void Start()
    {
        Time.timeScale = 1.0f;
        TitleMusic.GetComponent<AudioSource>().Play();
        TutorialPannel.SetActive(false);
    }

    void Update()
    {
        if (TutorialOpened == true & Input.GetMouseButton(0) || TutorialOpened == true & Input.GetKeyDown(KeyCode.Escape))
        {
            TutorialPannel.SetActive(false);
            TutorialOpened = false;
        }
    }

    public void FreePlay()
    {
        SceneManager.LoadScene("Free Play");
        TitleMusic.GetComponent<AudioSource>().Stop();
    }

    public void QuitGame()
    {
        Application.Quit();
        TitleMusic.GetComponent<AudioSource>().Stop();
    }

    public void MusicMuteTitle()
    {
        if (MusicMuted == false)
        {
            TitleMusic.GetComponent<AudioSource>().Pause();
            MusicMuted = true;

            MuteMusicButtonTitle.GetComponent<Image>().overrideSprite = MusicDisabledTitle;
        }
        else
        {
            TitleMusic.GetComponent<AudioSource>().Play();
            MusicMuted = false;

            MuteMusicButtonTitle.GetComponent<Image>().overrideSprite = MusicEnabledTitle;
        }
    }

    public void StartButton()
    {
        SceneManager.LoadScene("Stage1");
        TitleMusic.GetComponent<AudioSource>().Stop();
    }

    public void TutorialButton()
    {
        TutorialOpened = true;
        TutorialPannel.SetActive(true);
    }
    public void TutorialExitButton()
    {
        TutorialOpened = false;
        TutorialPannel.SetActive(false);
    }

    public void ToShop()
    {
        SceneManager.LoadScene("Shop");
    }
}
