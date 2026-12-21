using UnityEngine;

public class Shadow : MonoBehaviour
{

    public Transform pet;

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = new Vector3(pet.position.x, transform.position.y, transform.position.z);
    }
}
