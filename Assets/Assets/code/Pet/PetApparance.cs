using UnityEngine;

public class PetApparance : MonoBehaviour
{
    public SpriteRenderer petRenderer;
    public Sprite SleepingSprite;
    public Sprite ChillSprite;
    public PetController pet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (pet.sleeping == true)
        {
            petRenderer.sprite = SleepingSprite;
        }
        else
        {
            petRenderer.sprite = ChillSprite;
        }
    }
}
