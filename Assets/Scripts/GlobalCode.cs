using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalCode : MonoBehaviour
{
    public static int LevelNumber = 1;
    public static int Fans = 1;
    public static float Money = 5;

    public GameObject global;
    public GameObject FanCount;
    public GameObject MoneyCount;

    public static int SkinNumber;

    private void Awake()
    {
        FanCount.GetComponent<TextMeshProUGUI>().text = "Current Fans: " + Fans;
        MoneyCount.GetComponent<TextMeshProUGUI>().text = "Money: " + Money.ToString("0.00");
        if (Fans <= 1)
        {
            FanCount.GetComponent<TextMeshProUGUI>().text = "Current Fans: Your Mom";
        }
        if (Money < 0)
        {
            MoneyCount.GetComponent<TextMeshProUGUI>().text = "Current Balance: In Debt";
        }
    }

    //skin = 1 = default
    //skin = 2 = Gold
    //skin = 3 = Emoji

}
