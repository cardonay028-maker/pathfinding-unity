# Pathfinding en Unity - Guardianes del Bosque

Taller de Unity: pathfinding. Prototipo 2D donde un Guardian (rojo) persigue al jugador (azul) con A* implementado en C# sobre una cuadricula. Hay paredes, rocas y zonas de pantano que cuestan mas de cruzar. Tambien incluye un ejemplo en 3D con NavMeshAgent.

Video: (pegar enlace de YouTube o Loom)

## Como abrirlo

1. Descargar o clonar el repositorio.
2. Crear un proyecto nuevo **2D** en Unity Hub (Unity 2022.3 o superior).
3. Reemplazar la carpeta `Assets` del proyecto por la de este repositorio.
4. Al volver a Unity, la escena `Assets/Scenes/Pathfinding.unity` se crea sola y queda abierta con todo en la Hierarchy.
5. Play y mover el cuadro azul con WASD o las flechas. Para ver la cuadricula y las rutas, activar Gizmos en la vista Scene.

Colores de los gizmos: rojo = obstaculo, marron = pantano, celeste = ruta calculada, verde = camino que sigue el enemigo.

## Scripts

| Script | Que hace |
| --- | --- |
| Heap.cs | Cola de prioridad para la lista abierta de A* |
| Node.cs | Celda de la cuadricula (costos G, H, F) |
| GridManager.cs | Crea la cuadricula y detecta obstaculos y pantano |
| AStarPathfinder.cs | Algoritmo A* con heuristica de 8 direcciones |
| PathFollower.cs | Enemigo que recalcula la ruta y la sigue |
| PlayerController.cs | Movimiento del jugador |
| NavMeshChaser3D.cs | Ejemplo 3D con NavMeshAgent (necesita NavMeshSurface y bake) |
| Editor/ArmarEscena.cs | Arma la escena de prueba automaticamente al abrir el proyecto |
