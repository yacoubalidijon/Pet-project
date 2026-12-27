using System.Collections;
using UnityEngine;

public class PetMovement : MonoBehaviour
{
    private Coroutine WalkCouroutine;
    public PetController pet;
    public RoomManagement room;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float MovementSpeed;
    public float JumpForce;
    public Rigidbody2D rb;
    public Vector3 velocity = Vector3.zero;
    public bool IsWalking = false;
    public bool IsJumping;
    public bool IsGrounded;
    public float horizontalMovement;
    public float timerWalk = 0f;
    public int PetDirection;

    void Start()
    {
        PetDirection = Random.Range(-1,2);
    }

    void MovePet(float _horizontalMovement)
    {
        rb.linearVelocity = new Vector2(_horizontalMovement, rb.linearVelocity.y);

        if (IsJumping == true && IsGrounded == true)
        {
            rb.AddForce(Vector2.up *JumpForce, ForceMode2D.Impulse);
            IsJumping = false;
            IsGrounded = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGrounded = true;
        }
    }

    void FixedUpdate()
    {
        timerWalk += Time.deltaTime;
        if (!pet.freedom)
        {
            if (WalkCouroutine != null)
            {
                StopCoroutine(WalkCouroutine);
                WalkCouroutine = null;
            }

            horizontalMovement = Input.GetAxis("Horizontal") * MovementSpeed;
        
            
        }

        else if(pet.freedom == true && WalkCouroutine == null)
        {
            WalkCouroutine = StartCoroutine(PetAutonomous());
        }
        MovePet(horizontalMovement);
        if (horizontalMovement < 0)
            {
                if(pet.sleeping == false)
                {
                    if(room.Inside == true)
                    {
                        transform.localScale= new Vector3(4, 4, 1);
                    }
                    else
                    {
                        transform.localScale= new Vector3(2, 2, 1);
                    }
                } 
            }
            if (horizontalMovement > 0)
            {
                
                if(pet.sleeping == false)
                {
                    if(room.Inside == true)
                    {
                        transform.localScale= new Vector3(-4, 4, 1);
                    }
                    else
                    {
                        transform.localScale= new Vector3(-2, 2, 1);
                    } 
                }
            }
        
    }

IEnumerator PetAutonomous()
    {
        while(true)
        {
            Debug.Log(PetDirection);
            horizontalMovement = PetDirection * 2;
            yield return new WaitForSeconds(1f);
            horizontalMovement = 0;
            yield return new WaitForSeconds(2f);
            PetDirection = Random.Range(-1,2);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log("Saut détecté !");
            IsJumping = true;
            
        }
    }
}
