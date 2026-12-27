using UnityEngine;

public class AButton : MonoBehaviour
{
    public RoomManagement room;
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
                if (room.ActualRoom == 1)
                {
                    pet.Feed();
                    Debug.Log("Manger");
                }
                else if (room.ActualRoom == 3)
                {
                    if (pet.sleeping == false)
                    {
                        pet.sleeping = true;
                        pet.transform.position = new Vector3(0, -1.85f, 0);
                    }
                    else
                    {
                        pet.sleeping = false;
                        pet.timerSleep = 0;
                        pet.transform.localPosition = new Vector3(0, -1.4f, 0);
                    }
                    
                }
            }
    }
}
}
