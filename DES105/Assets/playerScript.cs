using UnityEngine;

public class playerScript : MonoBehaviour
{


    public puzzleLogicScript logicScript;

    public Rigidbody2D playerRB;
    public SpriteRenderer spriterenderer;
    public Sprite[] playerSprite;
    private float runSpriteTimer = 0.2f;

    

    private float playerSpeed = 5.0f;
    private bool canMove = true;
    private bool usingTelescope = false;

    [SerializeField] private Transform selfCheck;
    [SerializeField] private LayerMask telescope;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (canMove == true) 
        {
            if (Input.GetKey(KeyCode.A))
            {
                playerRB.linearVelocity = new Vector2(-playerSpeed, playerRB.linearVelocity.y);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                playerRB.linearVelocity = new Vector2(playerSpeed, playerRB.linearVelocity.y);
            }
            else 
            {
                playerRB.linearVelocity = new Vector2(0f, playerRB.linearVelocity.y);
            }
        }


        if (playerRB.linearVelocity.x < 0.0f)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }


        if (Input.GetKeyDown(KeyCode.Space) && TelescopeCheck() == true)
        {
            logicScript.TelescopeCamera();
            canMove = !canMove;
            usingTelescope = !usingTelescope;
        }
        else if (usingTelescope == true)
        {
            
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }


        if (playerRB.linearVelocity.x == 0f) 
        {
            spriterenderer.sprite = playerSprite[0];
        }
        else if (runSpriteTimer > 0.0f)
        {
            spriterenderer.sprite = playerSprite[1];
            runSpriteTimer -= Time.deltaTime;
        }
        else if (runSpriteTimer > 0.0f)
        {
            spriterenderer.sprite = playerSprite[1];
            runSpriteTimer -= Time.deltaTime;
        }
        else
        {
            spriterenderer.sprite = playerSprite[2];
            runSpriteTimer -= Time.deltaTime;
            if (runSpriteTimer <= -0.2f)
            {
                runSpriteTimer = 0.2f;
            }
        }

        if (Time.timeScale == 0f) 
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
            spriterenderer.sprite = playerSprite[0];
        }
        

        
        




    }

    private bool TelescopeCheck()
    {
        return Physics2D.OverlapCircle(selfCheck.position, 0.2f, telescope);
    }
    public void ChangeCanMove() 
    {
        canMove = !canMove;
    }
}
