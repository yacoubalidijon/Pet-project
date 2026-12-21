using UnityEngine;

public class PetMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float MovementSpeed;
    public Rigidbody2D rb;
    public Vector3 velocity = Vector3.zero;

    void MovePet(float _horizontalMovement)
    {
        rb.linearVelocity = new Vector2(_horizontalMovement, rb.linearVelocity.y);
    } 

    void FixedUpdate()
    {
        float horizontalMouvement = Input.GetAxis("Horizontal") * MovementSpeed;
        MovePet(horizontalMouvement);
    }
}
