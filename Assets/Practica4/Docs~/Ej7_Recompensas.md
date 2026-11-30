# Ejercicio 7: recompensas

**Enunciado:** cada 100 puntos el jugador obtiene una recompensa que se muestra en la interfaz.

**Escena:** [`Ej7_Recompensas`](../Scenes/Ej7_Recompensas.unity). Recoge escudos hasta superar los 100 puntos.

**Cómo se hizo:** se parte del ejercicio 6. Cada 100 puntos se suma una medalla (esquina superior derecha) y aparece un aviso durante 3 segundos. Para poder seguir puntuando, un generador mantiene 6 escudos en la escena, creados a partir de los prefabs de cada tipo.

| Script | Función |
|---|---|
| [`GestorRecompensas.cs`](../Scripts/Ej7/GestorRecompensas.cs) | Cuenta las medallas y muestra el aviso. |
| [`GeneradorEscudos.cs`](../Scripts/Ej7/GeneradorEscudos.cs) | Repone los escudos recogidos en posiciones aleatorias. |
| [`ScoreManager.cs`](../Scripts/Ej5/ScoreManager.cs) | Acumula la puntuación y avisa del cambio. |
| [`InterfazPuntuacion.cs`](../Scripts/Ej6/InterfazPuntuacion.cs) | Muestra la puntuación. |
| [`PlayerCollector.cs`](../Scripts/Ej5/PlayerCollector.cs) | Detecta el escudo tocado. |
| [`Shield.cs`](../Scripts/Ej5/Shield.cs) | Tipo y valor del escudo. |
| [`PlayerMovement.cs`](../Scripts/Comun/PlayerMovement.cs) | Mueve el cubo. |

**Demo**

<img width="894" height="559" alt="ej7" src="https://github.com/user-attachments/assets/4f300c3e-8d97-4887-a1ff-3d19100b1771" />
