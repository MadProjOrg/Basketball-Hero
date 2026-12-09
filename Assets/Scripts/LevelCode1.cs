using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCode1 : MonoBehaviour
{
    public GameObject LevelText;

    [Header("Audio Happy")]
    public GameObject AudioTemp;
    public static GameObject Audio;
    public GameObject AudioTemp2;
    public static GameObject Audio2;
    public static AudioSource Source;
    public static AudioSource Source2;

    public AudioClip TempOneCheer;
    public AudioClip TempTwoCheer;
    public AudioClip TempThreeCheer;
    public AudioClip TempFourCheer;
    public AudioClip TempFourCheer2;
    public AudioClip TempFiveCheer;
    
    public static AudioClip OneCheer;
    public static AudioClip TwoCheer;
    public static AudioClip ThreeCheer;
    public static AudioClip FourCheer;
    public static AudioClip FourCheer2;
    public static AudioClip FiveCheer;

    public AudioClip TempDoraCheer;

    public static AudioClip DoraCheer;

    [Header("Audio Sad")]
    public GameObject AudioSadTemp;
    public static GameObject AudioSad;
    public GameObject AudioSadTemp2;
    public static GameObject AudioSad2;

    public static AudioSource SadSource;
    public static AudioSource SadSource2;

    public AudioClip AwwTemp;
    public AudioClip BooTemp;
    public AudioClip WahWahWahWahWaahTemp;
    public static AudioClip Aww;
    public static AudioClip Boo;
    public static AudioClip WahWahWahWahWaah;


    private void Start()
    {
        Audio = AudioTemp;
        Source = Audio.GetComponent<AudioSource>();
        Audio2 = AudioTemp2;
        Source2 = Audio2.GetComponent<AudioSource>();

        AudioSad = AudioSadTemp;
        SadSource = AudioSad.GetComponent<AudioSource>();
        AudioSad2 = AudioSadTemp2;
        SadSource2 = AudioSad2.GetComponent<AudioSource>();

        OneCheer = TempOneCheer;
        TwoCheer = TempTwoCheer;
        ThreeCheer = TempThreeCheer;
        FourCheer = TempFourCheer;
        FourCheer2 = TempFourCheer2;
        FiveCheer = TempFiveCheer;

        DoraCheer = TempDoraCheer;

        Aww = AwwTemp;
        Boo = BooTemp;
        WahWahWahWahWaah = WahWahWahWahWaahTemp;

}

    // Start is called before the first frame update
    private void Update()
    {
        int LevelNumber = GlobalCode.LevelNumber;
        LevelText.GetComponent<TextMeshProUGUI>().text = "Level " + LevelNumber;
    }

    public void NextLevelButton()
    {
        SceneManager.LoadScene("Stage1");
    }
    public void ReplayLevelButton()
    {
        SceneManager.LoadScene("Stage1");
    }
    public void Menu()
    {
        SceneManager.LoadScene("Title Scene");
    }

    public static void CroudSoundManager()
    {
        if (Scorescript.WinTrue == true)
        {
            if (GlobalCode.Fans == 1)
            {
                Source.clip = OneCheer;
                Source.Play();
                Source2.clip = DoraCheer;
                int TempRand = Random.Range(0, 1);
                if (TempRand == 0)
                {
                    Source2.Play();
                }
            }
            else if (GlobalCode.Fans < 27)
            {
                Source.clip = TwoCheer;
                Source.Play(); Debug.Log("Cheer Played");
                int TempRand = Random.Range(0, 4);
                if (TempRand == 0)
                {
                    Source2.Play();
                }
            }
            else if (GlobalCode.Fans < 48)
            {
                Source.clip = ThreeCheer;
                Source.Play(); Debug.Log("Cheer Played");
                int TempRand = Random.Range(0, 10);
                if (TempRand == 0)
                {
                    Source2.Play();
                }
            }
            else if (GlobalCode.Fans < 128)
            {
                int TempNum = Random.Range(0, 1);
                if (TempNum == 0)
                { Source.clip = FourCheer; }
                else
                { Source.clip = FourCheer2; }
                Source.Play(); Debug.Log("Cheer Played");
                int TempRand = Random.Range(0, 17);
                if (TempRand == 0)
                {
                    Source2.Play();
                }
            }
            else
            {
                Source.clip = FiveCheer; Source.Play(); Debug.Log("Cheer Played");
                int TempRand = Random.Range(0, 25);
                if (TempRand == 0)
                {
                    Source2.Play();
                }
            }
        }
        else
        {
            int tempNum = Random.Range(0, 1);
            if (tempNum == 0)
            {
                SadSource.clip = Aww;
            }
            else { SadSource.clip = Boo; }
            SadSource.Play();
            SadSource2.clip = WahWahWahWahWaah;
            SadSource2.Play();
        }
        
    }
}
