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

![Demostración](../Media~/ej3.gif)

| Inicio | Resultado |
|---|---|
| ![Inicio](../Media~/ej3_inicio.png) | ![Resultado](../Media~/ej3_resultado.png) |

## Capturas originales

<img width="410" alt="ej3a" src="https://github.com/user-attachments/assets/97e2f17b-a5e4-4661-acf5-671052fa26d8" /> <img width="410" alt="ej3b" src="https://github.com/user-attachments/assets/1b1c1528-f03d-461c-a609-4fbc25d48624" />
