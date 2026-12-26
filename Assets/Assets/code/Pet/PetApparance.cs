using UnityEngine;
using System.Collections;

public class PetApparance : MonoBehaviour
{
    private Coroutine walkCoroutine;
    public SpriteRenderer petRenderer;
    public Sprite SleepingSprite;
    public Sprite ChillSprite;
    public Sprite BoredSprite;
    public Sprite StandingSprite;
    public Sprite WalkingSprite1;
    public Sprite WalkingSprite2;
    public Sprite WalkingSprite3;
    public PetController pet;
    public PetMovement petMove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


IEnumerator WalkAnimation()
    {
        while(true)
        {
            petRenderer.sprite = WalkingSprite1;
            yield return new WaitForSeconds(0.2f);
            petRenderer.sprite = WalkingSprite2;
            yield return new WaitForSeconds(0.2f);
            petRenderer.sprite = WalkingSprite3;
            yield return new WaitForSeconds(0.2f);
            petRenderer.sprite = WalkingSprite2;
            yield return new WaitForSeconds(0.2f);
            
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (pet.sleeping == true)
        {
            petRenderer.sprite = SleepingSprite;
            transform.position = new Vector3(0, -1.85f, 0);
        }
        else if (pet.resting)
        {
            petRenderer.sprite = ChillSprite;
            transform.localPosition = new Vector3(transform.position.x, -1.4f, transform.position.z);
        }
        else if (walkCoroutine == null)
        {
            if (pet.fun <= 50)
            {
                petRenderer.sprite = BoredSprite;
            }
            else
            {
            petRenderer.sprite = StandingSprite;
            transform.localPosition = new Vector3(transform.position.x, -1.4f, transform.position.z);
            }
        }

        if (petMove.horizontalMovement != 0 && !pet.sleeping && !pet.resting)
{
        if (walkCoroutine == null)
        {
            walkCoroutine = StartCoroutine(WalkAnimation());
        }
    }
    else
    {
        if (walkCoroutine != null)
        {
            StopCoroutine(walkCoroutine);
            walkCoroutine = null;
        }
    }
    }
}
