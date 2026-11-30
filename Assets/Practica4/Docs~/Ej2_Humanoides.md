# Ejercicio 2: humanoides

**Enunciado:** sustituir los objetos geométricos por humanoides.

**Escena:** [`Ej2_Humanoides`](../Scenes/Ej2_Humanoides.unity). Mueve el cubo (WASD o flechas) contra el cilindro.

**Cómo se hizo:** misma mecánica del ejercicio 1. Las esferas rojas son ahora 3 Footman (`tipo 1`) y las verdes 2 Lich (`tipo 2`), con animación de reposo. El cubo y el cilindro se mantienen. Los humanoides usan como destino un punto al pie del cilindro (`PieCilindro`) para no elevarse.

| Script | Función |
|---|---|
| [`CilindroEmisor.cs`](../Scripts/Ej1_Ej2/CilindroEmisor.cs) | Emite el evento `OnColisionCubo`. |
| [`EsferaReactiva.cs`](../Scripts/Ej1_Ej2/EsferaReactiva.cs) | Movimiento de cada humanoide según su tipo. |
| [`PlayerMovement.cs`](../Scripts/Comun/PlayerMovement.cs) | Mueve el cubo. |

**Demo**

<img width="1056" height="516" alt="ej2" src="https://github.com/user-attachments/assets/4d0c637c-c5e9-481d-8c54-01e3d13b809b" />
