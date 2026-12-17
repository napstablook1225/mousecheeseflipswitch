using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class mouseScript : MonoBehaviour
{
    public Rigidbody2D mouseRB;
    public SpriteRenderer spriterenderer;
    public Transform mouseTransform;

    

    [SerializeField] private Transform frontRightCheck;
    [SerializeField] private Transform frontLeftCheck;
    [SerializeField] private Transform rightCheck;
    [SerializeField] private Transform leftCheck;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask destroyLayer;
    [SerializeField] private LayerMask goalLayer;

    private float moveSpeed = 10f;
    private bool moving = true;

    //1 = up, 2 = forward, 3 = down
    private int direction = 2;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (DestroyCheck() == true)
        {
            Destroy(gameObject);
        }
        else if (GoalCheck() == true) 
        {
            SceneManager.LoadScene("EndScene");
        }


        if (moving == true)
        {
            if (FrontRightCheck() == false && FrontLeftCheck() == false)
            {
                mouseRB.linearVelocity = new Vector2(moveSpeed, 0);
                direction = 2;

            }
            else if (direction == 1 && LeftCheck() == false)
            {
                mouseRB.linearVelocity = new Vector2(0, moveSpeed);
            }
            else if (RightCheck() == false)
            {
                mouseRB.linearVelocity = new Vector2(0, -moveSpeed);
                direction = 3;
            }
            else
            {
                mouseRB.linearVelocity = new Vector2(0, moveSpeed);
                direction = 1;
            }
            












        }

        if (mouseRB.linearVelocity.y > 0.0f) 
        {
            spriterenderer.transform.rotation = Quaternion.Euler(0, 0, 90);
        }
        else if (mouseRB.linearVelocity.y < 0.0f)
        {
            spriterenderer.transform.rotation = Quaternion.Euler(0, 0, 270);
        }
        else
        {
            spriterenderer.transform.rotation = Quaternion.Euler(0, 0, 0);
        }







    }
    private bool FrontRightCheck()
    {
        return Physics2D.OverlapBox(frontRightCheck.position, new Vector2(0.2f, 0.2f), wallLayer);
    }
    private bool FrontLeftCheck()
    {
        return Physics2D.OverlapBox(frontLeftCheck.position, new Vector2(0.2f, 0.2f), wallLayer);
    }
    private bool LeftCheck()
    {
        return Physics2D.OverlapCircle(leftCheck.position, 0.2f, wallLayer);
    }
    private bool RightCheck()
    {
        return Physics2D.OverlapCircle(rightCheck.position, 0.2f, wallLayer);
    }
    private bool DestroyCheck()
    {
        return Physics2D.OverlapCircle(transform.position, 0.5f, destroyLayer);
    }
    private bool GoalCheck()
    {
        return Physics2D.OverlapCircle(transform.position, 0.5f, goalLayer);
    }

}
