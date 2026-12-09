using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialTextManagement : MonoBehaviour
{
    public GameObject DialougeText;
    public GameObject Ball;
    public GameObject NextText;
    
    private TextMeshProUGUI DialougeTextText;


    public float launchSpeed;
    public int DialougeTextPage = 0;

    private bool ballSpawn = false;
    public bool WaitForSpaceBool = false;
    private bool spaceKeyPressed;

    public bool Public = false;
    private bool slowModeTutorial;
    private float rotationTutorial; 


    public void Start()
    {
        DialougeTextText = DialougeText.GetComponent<TextMeshProUGUI>();
        Ball.GetComponent<Transform>().position = new Vector2(0, 6);
        Ball.GetComponent<Rigidbody2D>().simulated = false;
        Time.timeScale = 1.0f;
        launchSpeed = 10f;
    }

    public void Update()
    {
        if (DialougeTextPage == 0)
        {
            DialougeTextText.text = "Welcome to Basketball Hero - 360 Dunk Pro";
        }
        if (DialougeTextPage == 1)
        {
            DialougeTextText.text = "The goal of the game is to follow the instuctions of the Coach";
        }
        if (DialougeTextPage == 2)
        {
            DialougeTextText.text = "There is the basketball, look at it bounce";
            Ball.GetComponent<Rigidbody2D>().simulated = true;
            if (ballSpawn == false)
            { 
                ballSpawn = true;
                Ball.GetComponent<Transform>().position = new Vector2(0, 0);
            }
        }
        if (DialougeTextPage == 3)
        {
            DialougeTextText.text = "Press 'SPACE' key to slow down time";
            slowModeTutorial = true;
            if (Public == false)
            {
                WaitForSpaceBool = true;
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    WaitForSpaceBool = false;
                    DialougeTextPage++;
                    Public = false;
                    Time.timeScale = 0.05f;
                }
            }
        }
        if (DialougeTextPage == 4)
        {
            DialougeTextText.text = "While time is slow, the ball will spin";
            if (slowModeTutorial == true)
            {
                Time.timeScale = 0.05f;
                if (rotationTutorial <= 360)
                {
                    rotationTutorial += Time.deltaTime * 3.75f;
                }
                else
                {
                    rotationTutorial = 0;
                    Ball.GetComponent<Transform>().Rotate(Vector3.zero);

                }
                Ball.GetComponent<Transform>().Rotate(0, 0, -rotationTutorial);
            }
        }
        if (DialougeTextPage == 5)
        {
            DialougeTextText.text = "Press 'SPACE' to launch the ball in the direction of the arrow";
            if (Public == false)
            {
                WaitForSpaceBool = true;
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    WaitForSpaceBool = false;
                    DialougeTextPage++;
                    Public = false;
                    Ball.GetComponent<Rigidbody2D>().velocity = Ball.GetComponent<Transform>().up * launchSpeed;
                    Time.timeScale = 1f;
                }
            }
        }
        if (DialougeTextPage == 6)
        {
            DialougeTextText.text = "Use 'SPACE' key and get the ball to go through the hoop";
            if (Public == false)
            {
                Public = true;
                WaitForSpaceBool = true;
            }
            spaceKeyPressed = false;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (spaceKeyPressed == false)
                {
                    rotationTutorial = 0;
                    if (slowModeTutorial == false)
                    {
                        slowModeTutorial = true;
                        spaceKeyPressed = true;
                        Time.timeScale = 0.02f;

                    }
                }
                if (spaceKeyPressed == false)
                {
                    if (slowModeTutorial == true)
                    {
                        slowModeTutorial = false;
                        spaceKeyPressed = true;
                        Time.timeScale = 1;
                    }
                }
            }
            if (slowModeTutorial == true)
            {
                Time.timeScale = 0.05f;
                if (rotationTutorial <= 360)
                {
                    rotationTutorial += Time.deltaTime * 3.75f;
                }
                else
                {
                    rotationTutorial = 0;
                    Ball.GetComponent<Transform>().Rotate(Vector3.zero);
                }
                Ball.GetComponent<Transform>().Rotate(0, 0, -rotationTutorial);
            }
            else
            {
                if (spaceKeyPressed == true)
                {
                    //code that makes ball launch
                    Ball.GetComponent<Rigidbody2D>().velocity = Ball.GetComponent<Transform>().up * launchSpeed;
                }
            }
        }


        if (WaitForSpaceBool == false)
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                DialougeTextPage++;
                Public = false;
            }
        }
        
    }

}
