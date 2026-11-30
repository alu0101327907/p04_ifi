# Ejercicio 6: interfaz de puntuación

**Enunciado:** partiendo del ejercicio anterior, crear una interfaz que muestre la puntuación que va obteniendo el cubo.

**Escena:** [`Ej6_Interfaz`](../Scenes/Ej6_Interfaz.unity). Pasa con el cubo por encima de los escudos.

**Cómo se hizo:** es la escena del ejercicio 5 con un `Canvas` y un componente `Text` en la esquina superior izquierda. `ScoreManager` lanza un evento al cambiar la puntuación y la interfaz actualiza el texto.

| Script | Función |
|---|---|
| [`InterfazPuntuacion.cs`](../Scripts/Ej6/InterfazPuntuacion.cs) | Se suscribe al evento y actualiza el texto. |
| [`ScoreManager.cs`](../Scripts/Ej5/ScoreManager.cs) | Acumula la puntuación y avisa del cambio. |
| [`PlayerCollector.cs`](../Scripts/Ej5/PlayerCollector.cs) | Detecta el escudo tocado. |
| [`Shield.cs`](../Scripts/Ej5/Shield.cs) | Tipo y valor del escudo. |
| [`PlayerMovement.cs`](../Scripts/Comun/PlayerMovement.cs) | Mueve el cubo. |

**Demo**

<img width="894" height="559" alt="ej6" src="https://github.com/user-attachments/assets/1fa6d6d0-3199-4777-a970-6a0f61930782" />
