using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopScript : MonoBehaviour
{
    public TextMeshProUGUI MoneyValue;
    public Sprite Buy;
    public Sprite Bought;
    public GameObject Error;
    public static AudioSource ErrorSound;
    public GameObject Buysound;
    public static AudioSource BuySound;


    [Header("Default")]
    public static bool purchasedDefault = true;

    [Header("Gold")]
    public GameObject goldButton;
    public static bool purchasedGold = false;

    [Header("Emoji")]
    public GameObject emojiButton;
    public static bool purchasedEmoji = false;
    
    [Header("Bronze")]
    public GameObject bronzeButton;
    public static bool purchasedBronze = false;
    
    [Header("Silver")]
    public GameObject silverButton;
    public static bool purchasedSilver = false;
    
    [Header("HIBS")]
    public GameObject HIBSButton;
    public static bool purchasedHIBS = false;

    void Awake()
    {
        ErrorSound = Error.GetComponent<AudioSource>();
        BuySound = Buysound.GetComponent<AudioSource>();
        refreshShop();
    }


    public void emojiBuyButton()
    {
        StartCoroutine(emojiBuy());
    }
    public IEnumerator emojiBuy()
    {
        if (purchasedEmoji == false)
        {
            if (GlobalCode.Money >= 500f)
            {
                purchasedEmoji = true;
                GlobalCode.Money -= 500f;
                refreshShop();
                BuySound.Play();
            }
            else if (GlobalCode.Money < 500f)
            {
                emojiButton.GetComponentInChildren<TextMeshProUGUI>().text = "Insufficent Funds";
                ErrorSound.Play();
                yield return new WaitForSeconds(1.5f);
                emojiButton.GetComponentInChildren<TextMeshProUGUI>().text = "Emoji Ball $500";
                refreshShop();
            }
        }
    }

    public void HIBSBuyButton()
    {
        StartCoroutine(HIBSBuy());
    }
    public IEnumerator HIBSBuy()
    {
        if (purchasedHIBS == false)
        {
            if (GlobalCode.Money >= 75)
            {
                purchasedHIBS = true;
                GlobalCode.Money -= 75;
                refreshShop();
                BuySound.Play();
            }
            else if (GlobalCode.Money < 75)
            {
                HIBSButton.GetComponentInChildren<TextMeshProUGUI>().text = "Insufficent Funds";
                ErrorSound.Play();
                yield return new WaitForSeconds(1.5f);
                HIBSButton.GetComponentInChildren<TextMeshProUGUI>().text = "HIBS Ball $75";
                refreshShop();
            }
        }
    }


    public void bronzeBuyButton()
    {
        StartCoroutine(bronzeBuy());
    }
    public IEnumerator bronzeBuy()
    {
        if (purchasedBronze == false)
        {
            if (GlobalCode.Money >= 250f)
            {
                purchasedBronze = true;
                GlobalCode.Money -= 250f;
                refreshShop();
                BuySound.Play();
            }
            else if (GlobalCode.Money < 250f)
            {
                bronzeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Insufficent Funds";
                ErrorSound.Play();
                yield return new WaitForSeconds(1.5f);
                bronzeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Bronze Ball $250";
                refreshShop();
            }
        }
    }


    public void sliverBuyButton()
    {
        StartCoroutine(silverBuy());
    }
    public IEnumerator silverBuy()
    {
        if (purchasedSilver == false)
        {
            if (GlobalCode.Money >= 1500)
            {
                purchasedSilver = true;
                GlobalCode.Money -= 1500;
                refreshShop();
                BuySound.Play();
            }
            else if (GlobalCode.Money < 1500)
            {
                silverButton.GetComponentInChildren<TextMeshProUGUI>().text = "Insufficent Funds";
                ErrorSound.Play();
                yield return new WaitForSeconds(1.5f);
                silverButton.GetComponentInChildren<TextMeshProUGUI>().text = "Silver Ball $1,500";
                refreshShop();
            }
        }
    }


    public void goldBuyButton()
    {
        StartCoroutine(goldBuy());
    }
    public IEnumerator goldBuy()
    {
        if (purchasedGold == false)
        {
            if (GlobalCode.Money >= 5000f)
            {
                purchasedGold = true;
                GlobalCode.Money -= 5000f;
                refreshShop();
                BuySound.Play();
            }
            else if (GlobalCode.Money < 5000f)
            {
                goldButton.GetComponentInChildren<TextMeshProUGUI>().text = "Insufficent Funds";
                ErrorSound.Play();
                yield return new WaitForSeconds(1.5f);
                goldButton.GetComponentInChildren<TextMeshProUGUI>().text = "Gold Ball $5,000";
                refreshShop();
            }
        }
    }




    private void refreshShop()
    {
        MoneyValue.text = "Money: $" + GlobalCode.Money.ToString("0.00");
        if (purchasedGold == true)
        {
            goldButton.GetComponentInChildren<TextMeshProUGUI>().text = "Gold Ball Owned";
            goldButton.GetComponent<Image>().sprite = Bought;
        }
        else
        {
            goldButton.GetComponentInChildren<TextMeshProUGUI>().text = "Gold Ball $5,000";
            goldButton.GetComponent<Image>().sprite = Buy;
        }

        if (purchasedEmoji == true)
        {
            emojiButton.GetComponentInChildren<TextMeshProUGUI>().text = "Emoji Ball Owned";
            emojiButton.GetComponent<Image>().sprite = Bought;
        }
        else
        {
            emojiButton.GetComponentInChildren<TextMeshProUGUI>().text = "Emoji Ball $500";
            emojiButton.GetComponent<Image>().sprite = Buy;
        }

        if (purchasedBronze == true)
        {
            bronzeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Bronze Ball Owned";
            bronzeButton.GetComponent<Image>().sprite = Bought;
        }
        else
        {
            bronzeButton.GetComponentInChildren<TextMeshProUGUI>().text = "Bronze Ball $250";
            bronzeButton.GetComponent<Image>().sprite = Buy;
        }

        if (purchasedSilver == true)
        {
            silverButton.GetComponentInChildren<TextMeshProUGUI>().text = "Silver Ball Owned";
            silverButton.GetComponent<Image>().sprite = Bought;
        }
        else
        {
            silverButton.GetComponentInChildren<TextMeshProUGUI>().text = "Silver Ball $1,500";
            silverButton.GetComponent<Image>().sprite = Buy;
        }

        if (purchasedHIBS == true)
        {
            HIBSButton.GetComponentInChildren<TextMeshProUGUI>().text = "HIBS Ball Owned";
            HIBSButton.GetComponent<Image>().sprite = Bought;
        }
        else
        {
            HIBSButton.GetComponentInChildren<TextMeshProUGUI>().text = "HIBS Ball $75";
            HIBSButton.GetComponent<Image>().sprite = Buy;
        }
    }

    public void Exit()
    {
        SceneManager.LoadScene("Title Scene");
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            GlobalCode.Money += 1000;
            refreshShop();
        }
    }
}
