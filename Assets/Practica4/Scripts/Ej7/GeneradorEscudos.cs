using System.Collections.Generic;
using UnityEngine;

// Repone los escudos recogidos para que se pueda seguir sumando puntos
public class GeneradorEscudos : MonoBehaviour
{
    public GameObject[] prefabsEscudo;
    public Transform jugador;
    public int escudosEnEscena = 6;
    public Vector2 zona = new Vector2(7f, 4f); // Mitad del área en X y en Z
    public float altura = 0.8f;
    public float distanciaMinima = 2f;         // Respecto al jugador y a otros escudos

    private readonly List<GameObject> escudos = new List<GameObject>();

    private void Update()
    {
        // Los escudos recogidos se destruyen y quedan a null
        escudos.RemoveAll(e => e == null);

        if (escudos.Count < escudosEnEscena)
            Generar();
    }

    private void Generar()
    {
        Vector3 posicion = new Vector3(
            Random.Range(-zona.x, zona.x), altura, Random.Range(-zona.y, zona.y));

        // Si el sitio está ocupado se vuelve a intentar en el siguiente frame
        if (Cerca(posicion, jugador.position)) return;
        foreach (GameObject e in escudos)
            if (Cerca(posicion, e.transform.position)) return;

        GameObject prefab = prefabsEscudo[Random.Range(0, prefabsEscudo.Length)];
        escudos.Add(Instantiate(prefab, posicion, prefab.transform.rotation));
    }

    private bool Cerca(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0f;
        return Vector3.Distance(a, b) < distanciaMinima;
    }
}
