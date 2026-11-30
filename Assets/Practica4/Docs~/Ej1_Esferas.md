# Ejercicio 1: esferas

**Enunciado:** al colisionar el cubo con el cilindro, las esferas de tipo 1 (rojas) van hacia una esfera de tipo 2 (verde) fijada de antemano y las de tipo 2 van hacia el cilindro.

**Escena:** [`Ej1_Esferas`](../Scenes/Ej1_Esferas.unity). Mueve el cubo (WASD o flechas) contra el cilindro.

**Cómo se hizo:** 3 esferas rojas con el tag `tipo 1`, 2 verdes con `tipo 2`, un cubo con `Rigidbody` y un cilindro. El cilindro detecta la colisión con `OnCollisionEnter` y lanza un evento al que están suscritas las esferas. Las rojas persiguen a `EsferaVerde 1`, que a su vez va al cilindro.

| Script | Función |
|---|---|
| [`CilindroEmisor.cs`](../Scripts/Ej1_Ej2/CilindroEmisor.cs) | Emite el evento `OnColisionCubo`. |
| [`EsferaReactiva.cs`](../Scripts/Ej1_Ej2/EsferaReactiva.cs) | Se suscribe al evento y se mueve según su tipo. |
| [`PlayerMovement.cs`](../Scripts/Comun/PlayerMovement.cs) | Mueve el cubo. |

**Demo**

<img width="1056" height="516" alt="ej1" src="https://github.com/user-attachments/assets/f0024f5f-baa6-4edc-9b68-8f3d63a145bf" />
