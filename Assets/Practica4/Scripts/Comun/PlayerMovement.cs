using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float speed = 5f;

    private void Update()
    {
        // Leer input del teclado (WASD o flechas) con el Input System
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        // Crear el vector de dirección
        Vector3 direction = Vector3.zero;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) direction += Vector3.forward;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) direction += Vector3.back;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) direction += Vector3.left;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) direction += Vector3.right;

        // Mover el personaje
        transform.Translate(direction.normalized * speed * Time.deltaTime);
    }
}
