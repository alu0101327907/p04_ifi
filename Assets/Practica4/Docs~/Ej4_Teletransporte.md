# Ejercicio 4: teletransporte y orientación

**Enunciado:** al acercarse el cubo al objeto de referencia, los humanoides del grupo 1 se teletransportan a un escudo objetivo y los del grupo 2 se orientan hacia un objeto de la escena.

**Escena:** [`Ej4_Teletransporte`](../Scenes/Ej4_Teletransporte.unity). Acerca el cubo al cilindro.

**Cómo se hizo:** el objeto de referencia es el cilindro. `ProximityManager` compara la distancia con un umbral de 1,5 y se dispara una sola vez. Los Footman aparecen delante del escudo, separados con un desplazamiento propio, y los Lich giran hacia la esfera rosa (`ObjetoMirada`).

| Script | Función |
|---|---|
| [`CubeProximityManager.cs`](../Scripts/Ej4/CubeProximityManager.cs) | Detecta la proximidad y avisa a ambos grupos. |
| [`HumanoideTipo1.cs`](../Scripts/Ej4/HumanoideTipo1.cs) | Teletransporta al humanoide. |
| [`HumanoideTipo2.cs`](../Scripts/Ej4/HumanoideTipo2.cs) | Orienta al humanoide hacia el objetivo. |
| [`PlayerMovement.cs`](../Scripts/Comun/PlayerMovement.cs) | Mueve el cubo. |

**Demo**
<img width="1056" height="516" alt="ej4" src="https://github.com/user-attachments/assets/75fbc2de-ea20-4f19-8ea9-10ca5fb44260" />
