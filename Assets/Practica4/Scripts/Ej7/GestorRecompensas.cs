using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Cada 100 puntos el jugador gana una medalla que se muestra en la interfaz
public class GestorRecompensas : MonoBehaviour
{
    public Text textoMedallas;
    public Text textoAviso;
    public int puntosPorRecompensa = 100;
    public float segundosAviso = 3f;

    private int medallas = 0;
    private Coroutine aviso;

    public int Medallas => medallas;

    private void Start()
    {
        textoMedallas.text = "Medallas: 0";
        textoAviso.text = "";
        ScoreManager.Instance.OnPuntuacionCambiada += Comprobar;
    }

    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnPuntuacionCambiada -= Comprobar;
    }

    private void Comprobar(int puntos)
    {
        // Número de recompensas que corresponden a la puntuación actual
        int conseguidas = puntos / puntosPorRecompensa;
        if (conseguidas <= medallas) return;

        medallas = conseguidas;
        textoMedallas.text = $"Medallas: {medallas}";
        Debug.Log($"[RECOMPENSA] Medalla {medallas} conseguida");

        if (aviso != null) StopCoroutine(aviso);
        aviso = StartCoroutine(MostrarAviso());
    }

    private IEnumerator MostrarAviso()
    {
        textoAviso.text = $"¡Recompensa! Has llegado a {medallas * puntosPorRecompensa} puntos";
        yield return new WaitForSeconds(segundosAviso);
        textoAviso.text = "";
    }
}
