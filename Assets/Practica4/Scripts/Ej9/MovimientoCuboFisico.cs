using UnityEngine;
using UnityEngine.InputSystem;

// El cubo es un objeto físico: se mueve aplicando fuerzas a su Rigidbody
[RequireComponent(typeof(Rigidbody))]
public class MovimientoCuboFisico : MonoBehaviour
{
    public float fuerza = 30f;

    private Rigidbody cuerpo;
    private Vector3 direccion;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        direccion = Vector3.zero;
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) direccion += Vector3.forward;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) direccion += Vector3.back;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) direccion += Vector3.left;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) direccion += Vector3.right;
        direccion.Normalize();
    }

    // La física se actualiza en FixedUpdate
    private void FixedUpdate()
    {
        cuerpo.AddForce(direccion * fuerza, ForceMode.Force);
    }
}
