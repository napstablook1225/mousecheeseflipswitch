using Unity.VisualScripting;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class buttonScript : MonoBehaviour
{


    public puzzleLogicScript logicScript;


    public AudioSource bellSound;

    public GameObject mouse;

    public playerScript playerscript;
    

    private float buttonTimer = 2f;
    private bool pressed = false;


    [SerializeField] private Transform playerCheck;
    [SerializeField] private LayerMask playerLayer;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && PlayerCheck() == true && pressed == false && GameObject.FindWithTag("Mouse") == null)
        {

            
            pressed = true;
            bellSound.Play();
            

            Instantiate(mouse, new Vector3(-12f, 1.2f, 0.01f), transform.rotation);
            logicScript.GameStartOrEnd();
            
            logicScript.MouseCamera();
            playerscript.ChangeCanMove();
            



        }
        else if (pressed == true && buttonTimer >= 0.0f)
        {
            buttonTimer -= Time.deltaTime;
            
            
        }
        else if (pressed == true) 
        {
            pressed = false;
            
            buttonTimer = 2f;
            

        }







    }

    private bool PlayerCheck()
    {
        return Physics2D.OverlapBox(playerCheck.position, new Vector2(0.3f, 0.3f), playerLayer);
    }

    public GameObject ReturnMouse() 
    {
        
        return mouse;
    }
}
