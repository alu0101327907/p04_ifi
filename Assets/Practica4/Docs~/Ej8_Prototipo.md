# Ejercicio 8: escena del prototipo

**Enunciado:** generar una escena con elementos que se ajusten a la escena del prototipo y alguna de las mecánicas anteriores.

**Escena:** [`Ej8_Prototipo`](../Scenes/Ej8_Prototipo.unity). Como prototipo se ha tomado lo desarrollado en los ejercicios anteriores, reunido en un campamento con paisaje *low poly*.

**Cómo jugar:** mueve el cubo (WASD o flechas).

- Recoge los escudos sueltos para sumar puntos; cada 100 se gana una medalla.
- Toca un Lich para que avancen los Footman, o un Footman para que avancen los Lich.
- Acércate al tótem amarillo: los Footman se teletransportan y los Lich miran a la esfera rosa.

**Cómo se hizo:** se reutilizan los scripts anteriores, sin código nuevo. El cubo es físico; el recolector de escudos está en un objeto hijo (`Recolector`) para que el cubo conserve su colisión. Los escudos del fondo son los objetivos de los humanoides y no se recogen.

| Mecánica | Scripts |
|---|---|
| Movimiento físico (ej. 9) | [`MovimientoCuboFisico`](../Scripts/Ej9/MovimientoCuboFisico.cs) |
| Humanoides y escudos (ej. 3) | [`CuboEmisor`](../Scripts/Ej3/CuboEmisor.cs), [`HumanoideReceptor`](../Scripts/Ej3/HumanoideReceptor.cs), [`EscudoReceptor`](../Scripts/Ej3/EscudoReceptor.cs) |
| Teletransporte (ej. 4) | [`CubeProximityManager`](../Scripts/Ej4/CubeProximityManager.cs), [`HumanoideTipo1`](../Scripts/Ej4/HumanoideTipo1.cs), [`HumanoideTipo2`](../Scripts/Ej4/HumanoideTipo2.cs) |
| Recolección (ej. 5) | [`PlayerCollector`](../Scripts/Ej5/PlayerCollector.cs), [`Shield`](../Scripts/Ej5/Shield.cs), [`ScoreManager`](../Scripts/Ej5/ScoreManager.cs) |
| Interfaz y recompensas (ej. 6 y 7) | [`InterfazPuntuacion`](../Scripts/Ej6/InterfazPuntuacion.cs), [`GestorRecompensas`](../Scripts/Ej7/GestorRecompensas.cs), [`GeneradorEscudos`](../Scripts/Ej7/GeneradorEscudos.cs) |

**Demo**

<img width="894" height="559" alt="ej8" src="https://github.com/user-attachments/assets/78f26c7a-b6b1-4369-aaf1-e55351053fc3" />
