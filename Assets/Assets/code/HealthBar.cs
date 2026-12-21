using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image HealthFill;
    public Image HungerFill;
    public PetController pet;

    // Update is called once per frame
    void Update()
    {
        HealthFill.fillAmount = pet.health / 100f;
        HungerFill.fillAmount = pet.hunger /100f;
    }
}
