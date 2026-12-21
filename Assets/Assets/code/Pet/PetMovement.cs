using UnityEngine;

public class PetMovement : MonoBehaviour
{
    public PetController pet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float MovementSpeed;
    public Rigidbody2D rb;
    public Vector3 velocity = Vector3.zero;
    public bool walking = false;
    public float horizontalMovement;

    void MovePet(float _horizontalMovement)
    {
        rb.linearVelocity = new Vector2(_horizontalMovement, rb.linearVelocity.y);
    } 

    void FixedUpdate()
    {
        horizontalMovement = Input.GetAxis("Horizontal") * MovementSpeed;
        MovePet(horizontalMovement);

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            if(pet.sleeping == false)
            {
                transform.localScale= new Vector3(4, 4, 1);
            } 
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            
            if(pet.sleeping == false)
            {
            transform.localScale= new Vector3(-4, 4, 1); 
            }
        }
    }
}
