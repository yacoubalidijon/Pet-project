using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image HealthFill;
    public PetController pet;

    // Update is called once per frame
    void Update()
    {
        HealthFill.fillAmount = pet.health / 100f;
    }
}
