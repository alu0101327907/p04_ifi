# Ejercicio 5: recolección de escudos

**Enunciado:** recolectar escudos que actualicen la puntuación; los de tipo 1 suman 5 puntos y los de tipo 2, 10. La puntuación se muestra en la consola.

**Escena:** [`Ej5_Recoleccion`](../Scenes/Ej5_Recoleccion.unity). Pasa con el cubo por encima de los escudos y mira la consola.

**Cómo se hizo:** 3 escudos de cada tipo con colliders *trigger* y un cubo cinemático. Al entrar en un escudo, se suma su valor y el escudo desaparece.

| Script | Función |
|---|---|
| [`PlayerCollector.cs`](../Scripts/Ej5/PlayerCollector.cs) | Detecta el escudo tocado (`OnTriggerEnter`). |
| [`Shield.cs`](../Scripts/Ej5/Shield.cs) | Tipo y valor del escudo. |
| [`ScoreManager.cs`](../Scripts/Ej5/ScoreManager.cs) | Acumula la puntuación y la escribe en la consola. |
| [`PlayerMovement.cs`](../Scripts/Comun/PlayerMovement.cs) | Mueve el cubo. |

![Demostración](../Media~/ej5.gif)

| Inicio | Tras recoger cuatro escudos |
|---|---|
| ![Inicio](../Media~/ej5_inicio.png) | ![Resultado](../Media~/ej5_resultado.png) |
