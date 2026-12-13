using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public Slider barraVida;
    public Slider barraStamina;

    public void ActualizarVida(float actual, float max)
    {
        if (barraVida != null)
        {
            barraVida.value = Mathf.Clamp01(actual / max);
        }
    }

    public void ActualizarStamina(float actual, float max)
    {
        if (barraStamina != null)
        {
            barraStamina.value = Mathf.Clamp01(actual / max);
        }
    }
}
