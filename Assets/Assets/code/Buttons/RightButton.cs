using UnityEngine;

public class RightButton : MonoBehaviour
{

    public GameObject livingRoom;
    public GameObject bedroom;
    public LayerMask clickableLayers;
    public bool InLivingRoom;
    public bool InBedroom;
    public PetController pet;

    void Start()
    {
        livingRoom.SetActive(true);
        bedroom.SetActive(false);
        InLivingRoom = true;
        InBedroom = false;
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
                livingRoom.SetActive(true);
                bedroom.SetActive(false);
                InLivingRoom = true;
                InBedroom = false;
            }
    }
}
}
