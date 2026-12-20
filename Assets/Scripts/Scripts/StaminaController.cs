using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    public float maxStamina;
    public float currentStamina;
    public float secondsToFill;
    public float regenRate;
    public Slider staminaBarUI;

    public void SpendStamina(float staminaChange)
    {
        
        StopAllCoroutines();
        currentStamina -= staminaChange;
        staminaBarUI.value = currentStamina / maxStamina;
        StartCoroutine(RegenerateStamina());
    }


    public IEnumerator RegenerateStamina()
    {
        yield return new WaitForSeconds(secondsToFill);

        while (currentStamina < maxStamina)
        {
            currentStamina += Time.deltaTime * regenRate;
            staminaBarUI.value = currentStamina / maxStamina;
            yield return null;
        }
        currentStamina = maxStamina;
    }
    public bool CanPerform(float cost)
    {
        return (currentStamina - cost) > 0;
    }
}
