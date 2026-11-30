using UnityEngine;
using UnityEngine.UI;

// Muestra en el Canvas la puntuación que va obteniendo el cubo
public class InterfazPuntuacion : MonoBehaviour
{
    public Text textoPuntuacion;

    private void Start()
    {
        ScoreManager.Instance.OnPuntuacionCambiada += Actualizar;
        Actualizar(ScoreManager.Instance.GetScore());
    }

    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnPuntuacionCambiada -= Actualizar;
    }

    private void Actualizar(int puntos)
    {
        textoPuntuacion.text = $"Puntuación: {puntos}";
    }
}
