using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder : MonoBehaviour
{
    GridManager grid;

    const int COSTO_RECTO = 10;
    const int COSTO_DIAGONAL = 14;

    void Awake()
    {
        grid = GetComponent<GridManager>();
    }

    // devuelve los puntos por los que hay que pasar, o null si no hay camino
    public List<Vector2> BuscarRuta(Vector2 inicio, Vector2 destino)
    {
        Node nodoInicio = grid.CaminableCercano(grid.NodoEn(inicio));
        Node nodoMeta = grid.CaminableCercano(grid.NodoEn(destino));
        if (nodoInicio == null || nodoMeta == null) return null;

        Heap<Node> abiertos = new Heap<Node>(grid.TotalNodos);
        HashSet<Node> cerrados = new HashSet<Node>();

        nodoInicio.gCost = 0;
        nodoInicio.hCost = Distancia(nodoInicio, nodoMeta);
        abiertos.Add(nodoInicio);

        while (abiertos.Count > 0)
        {
            Node actual = abiertos.RemoveFirst();
            cerrados.Add(actual);

            if (actual == nodoMeta)
                return ArmarRuta(nodoInicio, nodoMeta);

            foreach (Node vecino in grid.GetVecinos(actual))
            {
                if (!vecino.caminable || cerrados.Contains(vecino)) continue;

                int nuevoG = actual.gCost + Distancia(actual, vecino) + vecino.penalizacion;
                bool estaEnAbiertos = abiertos.Contains(vecino);

                if (nuevoG < vecino.gCost || !estaEnAbiertos)
                {
                    vecino.gCost = nuevoG;
                    vecino.hCost = Distancia(vecino, nodoMeta);
                    vecino.padre = actual;

                    if (!estaEnAbiertos)
                        abiertos.Add(vecino);
                    else
                        abiertos.UpdateItem(vecino);
                }
            }
        }
        return null;
    }

    List<Vector2> ArmarRuta(Node inicio, Node fin)
    {
        List<Node> nodos = new List<Node>();
        Node actual = fin;
        while (actual != inicio)
        {
            nodos.Add(actual);
            actual = actual.padre;
        }
        nodos.Reverse();
        grid.ultimaRuta = nodos;

        // solo me quedo con los puntos donde cambia la direccion
        List<Vector2> puntos = new List<Vector2>();
        Vector2 dirAnterior = Vector2.zero;
        for (int i = 1; i < nodos.Count; i++)
        {
            Vector2 dir = new Vector2(nodos[i - 1].x - nodos[i].x, nodos[i - 1].y - nodos[i].y);
            if (dir != dirAnterior)
                puntos.Add(nodos[i - 1].posicion);
            dirAnterior = dir;
        }
        if (nodos.Count > 0)
            puntos.Add(nodos[nodos.Count - 1].posicion);
        return puntos;
    }

    // distancia en 8 direcciones (10 recto, 14 diagonal)
    int Distancia(Node a, Node b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        if (dx > dy)
            return COSTO_DIAGONAL * dy + COSTO_RECTO * (dx - dy);
        return COSTO_DIAGONAL * dx + COSTO_RECTO * (dy - dx);
    }
}
