using UnityEngine;

public class switchScript : MonoBehaviour
{


    public playerScript player;

    private bool flipped = false;
    public SpriteRenderer spriterenderer;
    public Sprite[] switchsprite;

    public GameObject block;
    public puzzleLogicScript logicScript;

    public float yHeightUpper;
    public float yHeightLower;

    [SerializeField] private Transform playerCheck;
    [SerializeField] private LayerMask playerLayer;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && PlayerCheck() == true && logicScript.ReturnGameState() == false) 
        {
            Flip(block);
            flipped = !flipped;
            if (flipped == false)
            {
                spriterenderer.sprite = switchsprite[1];
            }
            else 
            {
                spriterenderer.sprite = switchsprite[0];
            }
        }



    }

    public void Flip(GameObject obj) 
    {
        if (flipped)
        {
            obj.transform.position = new Vector3(transform.position.x, yHeightLower, 0);
        }
        else 
        {
            obj.transform.position = new Vector3(transform.position.x, yHeightUpper, 0);
        }
    }

    private bool PlayerCheck()
    {
        return Physics2D.OverlapBox(playerCheck.position, new Vector2(0.3f, 0.3f), playerLayer);
    }




}
