using UnityEngine;

public class LeftButton : MonoBehaviour
{
    public RightButton room;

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
                Debug.Log("Cliqué !");
                livingRoom.SetActive(false);
                bedroom.SetActive(true);
                room.InLivingRoom = false;
                room.InBedroom = true;
            }
    }
}
}