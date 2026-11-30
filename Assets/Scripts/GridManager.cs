using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public Vector2 tamanoMapa = new Vector2(20, 12);
    public float radioNodo = 0.25f;

    public LayerMask capaObstaculos;
    public LayerMask capaPantano;
    public int costoPantano = 20;

    public bool mostrarGizmos = true;
    [System.NonSerialized] public List<Node> ultimaRuta;

    Node[,] grid;
    int celdasX, celdasY;

    public int TotalNodos { get { return celdasX * celdasY; } }

    void Start()
    {
        float diametro = radioNodo * 2;
        celdasX = Mathf.RoundToInt(tamanoMapa.x / diametro);
        celdasY = Mathf.RoundToInt(tamanoMapa.y / diametro);
        CrearGrid();
    }

    // se puede volver a llamar si un obstaculo se mueve
    public void CrearGrid()
    {
        Physics2D.SyncTransforms();
        grid = new Node[celdasX, celdasY];
        float diametro = radioNodo * 2;
        Vector2 abajoIzquierda = (Vector2)transform.position - tamanoMapa / 2f;

        for (int x = 0; x < celdasX; x++)
        {
            for (int y = 0; y < celdasY; y++)
            {
                Vector2 punto = abajoIzquierda + new Vector2(x * diametro + radioNodo, y * diametro + radioNodo);
                bool caminable = !Physics2D.OverlapCircle(punto, radioNodo * 0.9f, capaObstaculos);
                int penalizacion = 0;
                if (Physics2D.OverlapCircle(punto, radioNodo * 0.9f, capaPantano))
                    penalizacion = costoPantano;

                grid[x, y] = new Node(caminable, punto, x, y, penalizacion);
            }
        }
    }

    public List<Node> GetVecinos(Node nodo)
    {
        List<Node> vecinos = new List<Node>();

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                int nx = nodo.x + dx;
                int ny = nodo.y + dy;
                if (nx < 0 || nx >= celdasX || ny < 0 || ny >= celdasY) continue;

                // en diagonal no se puede pasar rozando una esquina bloqueada
                if (dx != 0 && dy != 0)
                {
                    if (!grid[nodo.x + dx, nodo.y].caminable) continue;
                    if (!grid[nodo.x, nodo.y + dy].caminable) continue;
                }

                vecinos.Add(grid[nx, ny]);
            }
        }
        return vecinos;
    }

    public Node NodoEn(Vector2 posicionMundo)
    {
        float px = (posicionMundo.x - transform.position.x + tamanoMapa.x / 2f) / tamanoMapa.x;
        float py = (posicionMundo.y - transform.position.y + tamanoMapa.y / 2f) / tamanoMapa.y;
        int x = Mathf.Clamp(Mathf.FloorToInt(celdasX * px), 0, celdasX - 1);
        int y = Mathf.Clamp(Mathf.FloorToInt(celdasY * py), 0, celdasY - 1);
        return grid[x, y];
    }

    // si el nodo esta bloqueado busca el caminable mas cercano
    public Node CaminableCercano(Node nodo)
    {
        if (nodo.caminable) return nodo;

        for (int radio = 1; radio < Mathf.Max(celdasX, celdasY); radio++)
        {
            for (int dx = -radio; dx <= radio; dx++)
            {
                for (int dy = -radio; dy <= radio; dy++)
                {
                    if (Mathf.Abs(dx) != radio && Mathf.Abs(dy) != radio) continue;
                    int x = nodo.x + dx;
                    int y = nodo.y + dy;
                    if (x < 0 || x >= celdasX || y < 0 || y >= celdasY) continue;
                    if (grid[x, y].caminable) return grid[x, y];
                }
            }
        }
        return null;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(transform.position, new Vector3(tamanoMapa.x, tamanoMapa.y, 0.1f));
        if (!mostrarGizmos || grid == null) return;

        float lado = radioNodo * 2 - 0.05f;
        foreach (Node n in grid)
        {
            if (!n.caminable) Gizmos.color = Color.red;
            else if (n.penalizacion > 0) Gizmos.color = new Color(0.6f, 0.4f, 0.1f);
            else Gizmos.color = new Color(1, 1, 1, 0.12f);
            Gizmos.DrawCube(n.posicion, new Vector3(lado, lado, 0.1f));
        }

        if (ultimaRuta != null)
        {
            Gizmos.color = Color.cyan;
            foreach (Node n in ultimaRuta)
                Gizmos.DrawCube(n.posicion, new Vector3(lado, lado, 0.1f));
        }
    }
}
