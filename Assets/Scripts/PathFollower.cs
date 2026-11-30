using System.Collections.Generic;
using UnityEngine;

// Enemigo que persigue al jugador usando A*
public class PathFollower : MonoBehaviour
{
    public Transform objetivo;
    public AStarPathfinder pathfinder;
    public float velocidad = 3f;
    public float tiempoRecalculo = 0.4f;

    List<Vector2> ruta;
    int indice;
    float proximoCalculo;

    void Update()
    {
        if (objetivo == null || pathfinder == null) return;

        if (Time.time >= proximoCalculo)
        {
            proximoCalculo = Time.time + tiempoRecalculo;
            List<Vector2> nueva = pathfinder.BuscarRuta(transform.position, objetivo.position);
            if (nueva != null && nueva.Count > 0)
            {
                ruta = nueva;
                indice = 0;
            }
        }

        Moverse();
    }

    void Moverse()
    {
        if (ruta == null || indice >= ruta.Count) return;

        Vector2 punto = ruta[indice];
        transform.position = Vector2.MoveTowards(transform.position, punto, velocidad * Time.deltaTime);

        if (Vector2.Distance(transform.position, punto) < 0.1f)
            indice++;
    }

    void OnDrawGizmos()
    {
        if (ruta == null) return;
        Gizmos.color = Color.green;
        for (int i = indice; i < ruta.Count; i++)
        {
            Vector2 desde = (i == indice) ? (Vector2)transform.position : ruta[i - 1];
            Gizmos.DrawLine(desde, ruta[i]);
            Gizmos.DrawSphere(ruta[i], 0.1f);
        }
    }
}
