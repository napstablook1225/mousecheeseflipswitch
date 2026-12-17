using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class puzzleLogicScript : MonoBehaviour
{

    public static float timervalue = 0.0f;


    public GameObject player;

    public TextMeshProUGUI timer;
    
    private float timerround = 0.0f;
    public playerScript playerscript;
    public GameObject camera;
    private GameObject mouse;

    public buttonScript buttonScript;

    private bool cameraFollowPlayer = true;
    private bool cameraFollowMouse = false;
    private bool cameraControl = false;
    private bool mouseRunning = false;

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timervalue = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {

        timervalue += Time.deltaTime;
        timerround = (float)Math.Round(timervalue, 0);
        timer.text = timerround.ToString();




        if (cameraFollowPlayer == true)
        {
            camera.transform.position = new Vector3(player.transform.position.x, 0, -5);
        }
        else if (cameraControl == true) {

            

            if (Input.GetKey(KeyCode.A))
            {
                camera.transform.position = new Vector3(camera.transform.position.x - Time.deltaTime * 10, 1, -5);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                camera.transform.position = new Vector3(camera.transform.position.x + Time.deltaTime * 10, 1, -5);
            }


        }
        else 
        {
            if (GameObject.FindWithTag("Mouse") != null)
            {
                camera.transform.position = new Vector3(mouse.transform.position.x, 1, -1);
            }
            else
            {
                MouseCamera();
                playerscript.ChangeCanMove();
                GameStartOrEnd();
            }
        }


        if (camera.transform.position.x < 0)
        {
            camera.transform.position = new Vector3(0, camera.transform.position.y, camera.transform.position.z);
        }
        else if (camera.transform.position.x > 8.2f)
        {
            camera.transform.position = new Vector3(8.2f, camera.transform.position.y, camera.transform.position.z);
        }



        if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            Time.timeScale = -(Time.timeScale - 1f);
        }


    }
    public void TelescopeCamera() 
    { 
        cameraFollowPlayer = !cameraFollowPlayer;
        cameraControl = !cameraControl;
        camera.transform.position = new Vector3(camera.transform.position.x, -(camera.transform.position.y - 1f), camera.transform.position.z);
    }
    public void MouseCamera() 
    {
        cameraFollowPlayer = !cameraFollowPlayer;
        cameraFollowMouse = !cameraFollowMouse;
        mouse = GameObject.FindWithTag("Mouse");
    }
    

    public bool CanPlayerMove(bool result) 
    {
        result = cameraFollowPlayer;
        return result;
    }
    public void GameStartOrEnd() 
    {
        mouseRunning = !mouseRunning;
    }
    public bool ReturnGameState() 
    {
        return mouseRunning;
    }

}
