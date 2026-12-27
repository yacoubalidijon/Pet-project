using UnityEngine;

public class BButton : MonoBehaviour
{
    public RoomManagement room;
    public PetController pet;
    public LayerMask clickableLayers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, clickableLayers);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                Debug.Log("Cliqué B");
                if (room.Inside == true)
                {
                    room.Inside = false;
                    pet.transform.localScale = new Vector3(2, 2, 1);
                    pet.transform.localPosition = new Vector3(0,-1.475268f,1);
                    pet.rb.gravityScale = 7;
                }
                else
                {
                    room.Inside = true;
                    room.ActualRoom = 0;
                    pet.transform.localScale = new Vector3(4, 4, 1);
                    pet.transform.localPosition = new Vector3(0, -1.4f, 1);
                    pet.rb.gravityScale = 0;
                    
                }
            }
    }
    }
}
