using UnityEngine;

public class AButton : MonoBehaviour
{
    public RightButton room;
    public PetController pet;

    public GameObject livingRoom;
    public GameObject bedroom;
    public LayerMask clickableLayers;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, clickableLayers);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                Debug.Log("Cliqué A !");
                if (room.InLivingRoom == true)
                {
                    pet.Feed();
                    Debug.Log("Manger");
                }
                else if (room.InBedroom == true)
                {
                    pet.sleeping = true;
                }
            }
    }
}
}
