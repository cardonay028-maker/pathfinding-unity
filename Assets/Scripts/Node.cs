using UnityEngine;

public class Node : IHeapItem<Node>
{
    public bool caminable;
    public Vector2 posicion;
    public int x, y;
    public int penalizacion;   // costo extra si es pantano

    public int gCost;
    public int hCost;
    public Node padre;

    public int fCost { get { return gCost + hCost; } }
    public int HeapIndex { get; set; }

    public Node(bool caminable, Vector2 posicion, int x, int y, int penalizacion)
    {
        this.caminable = caminable;
        this.posicion = posicion;
        this.x = x;
        this.y = y;
        this.penalizacion = penalizacion;
    }

    // el heap necesita que "mayor" signifique "mejor", por eso se invierte
    public int CompareTo(Node otro)
    {
        int resultado = fCost.CompareTo(otro.fCost);
        if (resultado == 0)
            resultado = hCost.CompareTo(otro.hCost);
        return -resultado;
    }
}
