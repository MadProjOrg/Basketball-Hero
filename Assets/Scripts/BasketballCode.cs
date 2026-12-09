using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

public class BasketballCode : MonoBehaviour
{
    [Header("References")]
    public GameObject ball;
    private Rigidbody2D ballBody;
    private Transform balltfm;
    private AudioSource ballaudio;

    public GameObject HoopShield;
    private BoxCollider2D HoopShieldBox;

    [Header("Movement Variables")]
    public bool slowMode;
    private bool spaceKeyPressed;
    private bool BallZoneBool;
    public float rotation;
    public float launchSpeed;
    public float rotationSpeed;
    private Vector2 ballVelocity;

    [Header("Zone Variables")]
    public static int ShotPoints;
    public int ShotTempPoints;
    public static bool in1ptZone = false;
    public static bool in2ptZone = false;
    public static bool in3ptZone = false;
    public bool isGrounded;
    public static bool buzzerBeater;
    public static bool gameOver = false;

    [Header("Fans Variables")]
    public static int FansTemp;
    public static bool FansBool;

    [Header("Cosmetics")]
    public Sprite Default;
    public Sprite HIBS;
    public Sprite Emoji;
    public Sprite Bronze;
    public Sprite Silver;
    public Sprite Gold;

    public GameObject toggleSkin;

    void Start()
    {
        slowMode = false;
        rotation = 0;
        launchSpeed = 10;
        balltfm = ball.GetComponent<Transform>();
        ballBody = ball.GetComponent<Rigidbody2D>();
        ballaudio = ball.GetComponent<AudioSource>();

        HoopShieldBox = HoopShield.GetComponent<BoxCollider2D>();
    }

    private void Awake()
    {
        buzzerBeater = false;
        gameOver = false;
        FansBool = false;
        if (GlobalCode.SkinNumber == 0)
        {
            toggleSkin.GetComponent<Image>().sprite = Default;
            ball.GetComponent<SpriteRenderer>().sprite = Default;

        }
        else if (GlobalCode.SkinNumber == 2)
        {
            toggleSkin.GetComponent<Image>().sprite = HIBS;
            ball.GetComponent<SpriteRenderer>().sprite = HIBS;
        }
        else if (GlobalCode.SkinNumber == 3)
        {
            toggleSkin.GetComponent<Image>().sprite = Emoji;
            ball.GetComponent<SpriteRenderer>().sprite = Emoji;
        }
        else if (GlobalCode.SkinNumber == 4)
        {
            toggleSkin.GetComponent<Image>().sprite = Bronze;
            ball.GetComponent<SpriteRenderer>().sprite = Bronze;
        }
        else if (GlobalCode.SkinNumber == 5)
        {
            toggleSkin.GetComponent<Image>().sprite = Silver;
            ball.GetComponent<SpriteRenderer>().sprite = Silver;
        }
        else if (GlobalCode.SkinNumber == 6)
        {
            toggleSkin.GetComponent<Image>().sprite = Gold;
            ball.GetComponent<SpriteRenderer>().sprite = Gold;
        }
        else
        {
            toggleSkin.GetComponent<Image>().sprite = Default;
            ball.GetComponent<SpriteRenderer>().sprite = Default;
            GlobalCode.SkinNumber = 0;
        }

    }
    

    void Update()
    {
        BuzzerBeaterBlock();
        ballVelocity = ball.GetComponent<Rigidbody2D>().velocity;
        if (buzzerBeater == false)
        {
            if (BallZoneBool == false)
            {
                spaceKeyPressed = false;

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    if (spaceKeyPressed == false)
                    {
                        rotation = 0;
                        if (slowMode == false)
                        {
                            slowMode = true;
                            spaceKeyPressed = true;
                            Time.timeScale = 0.02f;

                        }
                    }

                    if (spaceKeyPressed == false)
                    {
                        if (slowMode == true)
                        {
                            slowMode = false;
                            spaceKeyPressed = true;
                            Time.timeScale = 1;
                        }
                    }
                }

                if (slowMode == true)
                {
                    Time.timeScale = 0.05f;
                    if (rotation <= 360)
                    {
                        rotation += Time.deltaTime * rotationSpeed;
                    }
                    else
                    {
                        rotation = 0;
                        balltfm.Rotate(Vector3.zero);

                    }

                    balltfm.Rotate(0, 0, -rotation);


                }
                else
                {

                    if (spaceKeyPressed == true)
                    {
                        ballLaunchCode();
                    }
                }
            }
        }
    }
    private void LateUpdate()
    {
        isGrounded = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ballaudio.Play();
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D Trigger)
    {
        if (Trigger.tag == "NoBallZone")
        {
            BallZoneBool = true;
            slowMode = false;
            Time.timeScale = 1;
            if (Trigger.tag == "2ptZone") { in1ptZone = false; in2ptZone = true; in3ptZone = false; }
            else if (Trigger.tag == "3ptZone") { in1ptZone = false; in2ptZone = false; in3ptZone = true; }
            else { in1ptZone = true; in2ptZone = false; in3ptZone = false; }
        }
    }
    private void OnTriggerStay2D(Collider2D Trigger)
    {
        ballZoneCode(Trigger);
        if (Trigger.tag == "HoopGuard")
        {
            ball.GetComponent<Rigidbody2D>().velocity = Vector2.down * 5;
        }

        if (Trigger.tag == "Hoop")
        {
            ball.GetComponent<Rigidbody2D>().velocity = Vector2.down * 5;
        }
    }
    private void OnTriggerExit2D(Collider2D Trigger)
    {
        if (Trigger.tag == "NoBallZone")
        {
            BallZoneBool = false;
            in1ptZone = false;
            in2ptZone = false;
            in3ptZone = false;
        }
        ballZoneCode(Trigger);
    }

    private void ballLaunchCode()
    {
        if (ShotTempPoints == 1)
        {
            Debug.Log("1 pt shot");
            ShotPoints = 1;
            launchSpeed = 8;
        }
        else if (ShotTempPoints == 2)
        {
            Debug.Log("2 pt shot");
            ShotPoints = 2;
            launchSpeed = 11;
        }
        else if (ShotTempPoints == 3)
        {
            Debug.Log("3 pt shot");
            ShotPoints = 3;
            launchSpeed = 11.75f;
        }
        else
        { 
            Debug.Log("No zone, 1 pt shot");
            launchSpeed = 8;
        }

        ballBody.velocity = transform.up * launchSpeed;
    }

    public virtual void ballZoneCode(Collider2D Trigger)
    {
        if (Trigger.tag == "1ptZone")
        {ShotTempPoints = 1; }
        else if (Trigger.tag == "2ptZone")
        {ShotTempPoints = 2; }
        else if (Trigger.tag == "3ptZone")
        {ShotTempPoints = 3; }
        else
        {ShotTempPoints = 1; }
    }

    private void BuzzerBeaterBlock()
    {
        if (buzzerBeater == true)
        {
            Time.timeScale = 1;
            if (isGrounded == true)
            {
                gameOver = true;
            }
        }
    }
    public static void FanSystem()
    {
        if (FansBool == false) 
        {
            FansBool = true;
            if (Scorescript.WinTrue == true)
            {
                FansTemp = Scorescript.FanScoreCounter * Random.Range(0,1);
                FansTemp += Random.Range(0,2) * GlobalCode.LevelNumber;
                FansTemp += Random.Range(1, 6);
                GlobalCode.Fans += FansTemp;
                if (GlobalCode.LevelNumber <= 1)
                {
                    FansTemp = 0;
                    GlobalCode.Fans = 1;
                }

                GlobalCode.Money += GlobalCode.Fans * Random.Range(0.642f, 1.978f);
            }
            else
            {
                FansTemp = Scorescript.FanScoreCounter * Random.Range(0, 1);
                FansTemp += Random.Range(0, 1) * GlobalCode.LevelNumber;
                FansTemp += Random.Range(1, 8);
                GlobalCode.Fans -= FansTemp;
            }

            if (GlobalCode.Fans < 1)
            {
                GlobalCode.Fans = 1;
            }
            if (FansTemp < 0)
            {
                FansTemp = FansTemp * -1;
            }
        }
    }

    public void skinSystem()
    {
        if (GlobalCode.SkinNumber == 0)
        {
            if (ShopScript.purchasedHIBS == true)
            {
                GlobalCode.SkinNumber = 1;
                toggleSkin.GetComponent<Image>().sprite = HIBS;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "HIBS";
                ball.GetComponent<SpriteRenderer>().sprite = HIBS;
            }
            else if (ShopScript.purchasedEmoji == true)
            {
                GlobalCode.SkinNumber = 2;
                toggleSkin.GetComponent<Image>().sprite = Emoji;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Emoji";
                ball.GetComponent<SpriteRenderer>().sprite = Emoji;
            }
            else if (ShopScript.purchasedBronze == true)
            {
                GlobalCode.SkinNumber = 3;
                toggleSkin.GetComponent<Image>().sprite = Bronze;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Bronze";
                ball.GetComponent<SpriteRenderer>().sprite = Bronze;
            }
            else if (ShopScript.purchasedSilver == true)
            {
                GlobalCode.SkinNumber = 4;
                toggleSkin.GetComponent<Image>().sprite = Silver;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Silver";
                ball.GetComponent<SpriteRenderer>().sprite = Silver;
            }
            else if (ShopScript.purchasedGold == true)
            {
                GlobalCode.SkinNumber = 5;
                toggleSkin.GetComponent<Image>().sprite = Gold;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Gold";
                ball.GetComponent<SpriteRenderer>().sprite = Gold;
            }
        }

        //
        else if (GlobalCode.SkinNumber == 1)
        {
            if (ShopScript.purchasedEmoji == true)
            {
                GlobalCode.SkinNumber = 2;
                toggleSkin.GetComponent<Image>().sprite = Emoji;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Emoji";
                ball.GetComponent<SpriteRenderer>().sprite = Emoji;
            }
            else if (ShopScript.purchasedBronze == true)
            {
                GlobalCode.SkinNumber = 3;
                toggleSkin.GetComponent<Image>().sprite = Bronze;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Bronze";
                ball.GetComponent<SpriteRenderer>().sprite = Bronze;
            }
            else if (ShopScript.purchasedSilver == true)
            {
                GlobalCode.SkinNumber = 4;
                toggleSkin.GetComponent<Image>().sprite = Silver;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Silver";
                ball.GetComponent<SpriteRenderer>().sprite = Silver;
            }
            else if (ShopScript.purchasedGold == true)
            {
                GlobalCode.SkinNumber = 5;
                toggleSkin.GetComponent<Image>().sprite = Gold;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Gold";
                ball.GetComponent<SpriteRenderer>().sprite = Gold;
            }
            else
            {
                GlobalCode.SkinNumber = 0;
                toggleSkin.GetComponent<Image>().sprite = Default;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Default";
                ball.GetComponent<SpriteRenderer>().sprite = Default;
            }
        }

        else if (GlobalCode.SkinNumber == 2)
        {
            if (ShopScript.purchasedBronze == true)
            {
                GlobalCode.SkinNumber = 3;
                toggleSkin.GetComponent<Image>().sprite = Bronze;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Bronze";
                ball.GetComponent<SpriteRenderer>().sprite = Bronze;
            }
            else if (ShopScript.purchasedSilver == true)
            {
                GlobalCode.SkinNumber = 4;
                toggleSkin.GetComponent<Image>().sprite = Silver;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Silver";
                ball.GetComponent<SpriteRenderer>().sprite = Silver;
            }
            else if (ShopScript.purchasedGold == true)
            {
                GlobalCode.SkinNumber = 5;
                toggleSkin.GetComponent<Image>().sprite = Gold;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Gold";
                ball.GetComponent<SpriteRenderer>().sprite = Gold;
            }
            else
            {
                GlobalCode.SkinNumber = 0;
                toggleSkin.GetComponent<Image>().sprite = Default;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Default";
                ball.GetComponent<SpriteRenderer>().sprite = Default;
            }
        }
        else if (GlobalCode.SkinNumber == 3)
        {
            if (ShopScript.purchasedSilver == true)
            {
                GlobalCode.SkinNumber = 4;
                toggleSkin.GetComponent<Image>().sprite = Silver;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Silver";
                ball.GetComponent<SpriteRenderer>().sprite = Silver;
            }
            else if (ShopScript.purchasedGold == true)
            {
                GlobalCode.SkinNumber = 5;
                toggleSkin.GetComponent<Image>().sprite = Gold;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Gold";
                ball.GetComponent<SpriteRenderer>().sprite = Gold;
            }
            else
            {
                GlobalCode.SkinNumber = 0;
                toggleSkin.GetComponent<Image>().sprite = Default;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Default";
                ball.GetComponent<SpriteRenderer>().sprite = Default;
            }
        }
        else if (GlobalCode.SkinNumber == 4)
        {
            if (ShopScript.purchasedGold == true)
            {
                GlobalCode.SkinNumber = 5;
                toggleSkin.GetComponent<Image>().sprite = Gold;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Gold";
                ball.GetComponent<SpriteRenderer>().sprite = Gold;
            }
            else
            {
                GlobalCode.SkinNumber = 0;
                toggleSkin.GetComponent<Image>().sprite = Default;
                toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Default";
                ball.GetComponent<SpriteRenderer>().sprite = Default;
            }
        }
        else
        {
            GlobalCode.SkinNumber = 0;
            toggleSkin.GetComponent<Image>().sprite = Default;
            toggleSkin.GetComponentInChildren<TextMeshProUGUI>().text = "Default";
            ball.GetComponent<SpriteRenderer>().sprite = Default;
        }
    }

    public void ExitButton()
    {
        SceneManager.LoadScene("Title Scene");
    }
}
