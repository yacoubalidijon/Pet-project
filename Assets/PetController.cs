using System.Timers;
using Unity.VisualScripting;
using UnityEngine;

public class PetController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string PetName = "Sunny";
    public RoomManagement room;
    public GameObject dark;
    public Rigidbody2D rb;

    public int health = 100;
    public int hunger = 100;
    public int energy = 100;
    public int fun = 100;
    public float timer = 0f;
    public float timerHunger = 0f;
    public float timerHealth = 0f;
    public float timerSleep = 0f;
    public float timerEnergy = 0f;
    public float timerFun = 0f;
    public bool eat = false;
    public bool sleeping = false;
    public bool resting = true;
    public bool freedom = false;
    public GameObject Ground;

    public void Feed()
    {
        hunger += 5;

        if (hunger > 100)
        {
            hunger = 100;
        }
    }

    public void Play()
    {
        fun += 10;

        if (fun > 100)
        {
            fun = 100;
        }
    }

    public void Sleep()
    {
        dark.SetActive(true);
        timerSleep += Time.deltaTime;

        if(timerSleep >= 45f)
        {
            energy += 1;
            timerHunger = 0f;
            if (energy > 100)
            {
                energy = 100;
            }
            
        }
    }

    void Start()
    {
        Debug.Log("Bonjour, je suis " + PetName) ;
        dark.SetActive(false);
        transform.localPosition = new Vector3(0, -1.4f, 0);
    }

    // Update is called once per frame

    void OnMouseDown()
    {
        Debug.Log("Caress");
        fun += 5;
        if (fun > 100)
        {
            fun = 100;
        }
    }
    void Update()
    {
        timer += Time.deltaTime;
        timerHunger += Time.deltaTime;
        timerHealth += Time.deltaTime;
        timerFun += Time.deltaTime;

        if(timerHunger >= 30f)
        {
            hunger -= 1;
            timerHunger = 0f;
            if (hunger < 0)
            {
                hunger = 0;
            }
        }
        if (hunger == 0)
        {
            if (timerHealth >= 20f)
            {
                health -= 1;
                timerHealth = 0f;
                if (health == 0)
                {
                    Debug.Log("Bro est dead");
                }
            }
        }
        else
        {
            timerHealth = 0f;
        }
        if (room.ActualRoom != 3)
        {
            sleeping = false;
            timerSleep = 0f;
        }
        if (sleeping == true)
        {
            Sleep();
        }
        else
        {
            dark.SetActive(false);
        }

        if (timer >= 20f)
        {
            if(room.Inside == true)
            {
                resting = true;
            }
            else
            {
                freedom = true;
            }
        }
        if (Input.anyKey)
        {
            timer = 0f;
            resting = false;
            freedom = false;
        }

        if(timerFun >= 20f)
        {
            if(!freedom)
            {
                fun -= 1;
                timerFun = 0f;
                if (fun < 0)
                {
                    fun = 0;
                }
            }
            else
            {
                fun += 2;
                timerFun = 0f;
                if (fun > 100)
                {
                    fun = 100;
                }
            }
        }
    }
}
