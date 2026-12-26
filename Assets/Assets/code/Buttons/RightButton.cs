using UnityEngine;

public class RightButton : MonoBehaviour
{

    public GameObject livingRoom;
    public GameObject bedroom;
    public LayerMask clickableLayers;
    public PetController pet;
    public RoomManagement room;

    void Start()
    {
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, clickableLayers);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                Debug.Log("Cliqué !");
                room.ActualRoom += 1;
            if(room.ActualRoom > 3)
            {
                room.ActualRoom = 0;
            }
            }
    }
}
}
