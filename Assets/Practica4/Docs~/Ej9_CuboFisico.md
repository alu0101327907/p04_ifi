# Ejercicio 9: cubo físico

**Enunciado:** implementar el ejercicio 3 siendo el cubo un objeto físico.

**Escena:** [`Ej9_CuboFisico`](../Scenes/Ej9_CuboFisico.unity). Toca con el cubo un Lich y después un Footman.

**Cómo se hizo:** es la escena del ejercicio 3. El cubo tiene un `Rigidbody` con masa y gravedad y se mueve aplicando fuerzas con `AddForce` en `FixedUpdate`, en lugar de cambiar su posición. Así choca con los objetos y puede empujar los escudos físicos.

| Script | Función |
|---|---|
| [`MovimientoCuboFisico.cs`](../Scripts/Ej9/MovimientoCuboFisico.cs) | Aplica fuerzas al cubo según el teclado. |
| [`CuboEmisor.cs`](../Scripts/Ej3/CuboEmisor.cs) | Emite un evento según el humanoide tocado. |
| [`HumanoideReceptor.cs`](../Scripts/Ej3/HumanoideReceptor.cs) | Se mueve hacia su escudo y cambia de color al chocar. |
| [`EscudoReceptor.cs`](../Scripts/Ej3/EscudoReceptor.cs) | Define el tipo de escudo y le añade física. |

**Demo**

<img width="894" height="559" alt="ej9" src="https://github.com/user-attachments/assets/14afe606-6042-479d-be7c-e5894bb889e2" />
