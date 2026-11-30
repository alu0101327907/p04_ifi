# Ejercicio 3: humanoides y escudos

**Enunciado:** al tocar el cubo un humanoide de tipo 2, los de tipo 1 se acercan a un escudo seleccionado. Al tocar uno de tipo 1, los de tipo 2 van a los escudos de tipo 2, que son físicos. El humanoide que colisiona con ellos cambia de color.

**Escena:** [`Ej3_Escudos`](../Scenes/Ej3_Escudos.unity). Toca con el cubo un Lich y después un Footman (o al revés).

**Cómo se hizo:** 3 Footman (tipo 1) y 3 Lich (tipo 2) con collider y `Rigidbody` cinemático. Los Footman comparten un escudo de tipo 1 fijo; cada Lich va a su escudo de tipo 2, que recibe un `Rigidbody` con gravedad y puede caer al empujarlo. Los Lich cambian a un color aleatorio al chocar.

| Script | Función |
|---|---|
| [`CuboEmisor.cs`](../Scripts/Ej3/CuboEmisor.cs) | Emite un evento según el tipo de humanoide tocado. |
| [`HumanoideReceptor.cs`](../Scripts/Ej3/HumanoideReceptor.cs) | Se mueve hacia su escudo y cambia de color al chocar. |
| [`EscudoReceptor.cs`](../Scripts/Ej3/EscudoReceptor.cs) | Define el tipo de escudo y le añade física. |
| [`PlayerMovement.cs`](../Scripts/Comun/PlayerMovement.cs) | Mueve el cubo. |

**Demo**

<img width="1056" height="516" alt="ej3" src="https://github.com/user-attachments/assets/14647538-f35f-4611-9c94-b5dd8fa51457" />
