using System.Collections.Generic;
using UnityEngine;

public class RoomManagement : MonoBehaviour
{
    public int ActualRoom;
    public bool Inside = true;
    public GameObject LivingRoom;
    public GameObject BedRoom;
    public GameObject Bathroom;
    public GameObject Kitchen;
    public GameObject Bath;
    public GameObject Sky;
    public GameObject Ground;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActualRoom = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Inside == true)
        {
            Ground.SetActive(false);
            Sky.SetActive(false);
            if (ActualRoom == 0)
            {
                Inside = true;
                LivingRoom.SetActive(true);
                BedRoom.SetActive(false);
                Bathroom.SetActive(false);
                Bath.SetActive(false);
                Kitchen.SetActive(false);
            }

            else if (ActualRoom == 1)
            {
                LivingRoom.SetActive(false);
                BedRoom.SetActive(false);
                Bathroom.SetActive(false);
                Bath.SetActive(false);
                Kitchen.SetActive(true);
            }

            else if (ActualRoom == 2)
            {
                LivingRoom.SetActive(false);
                BedRoom.SetActive(false);
                Bathroom.SetActive(true);
                Bath.SetActive(true);
                Kitchen.SetActive(false);
            }
            else if (ActualRoom == 3)
            {
                LivingRoom.SetActive(false);
                BedRoom.SetActive(true);
                Bathroom.SetActive(false);
                Bath.SetActive(false);
                Kitchen.SetActive(false);
            }
        }
        else
        {
            ActualRoom = 0;
            Ground.SetActive(true);
            Sky.SetActive(true);
            LivingRoom.SetActive(false);
            BedRoom.SetActive(false);
            Bathroom.SetActive(false);
            Bath.SetActive(false);
            Kitchen.SetActive(false);
        }
    }
}
