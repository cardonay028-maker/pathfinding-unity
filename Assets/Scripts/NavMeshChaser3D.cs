using UnityEngine;
using UnityEngine.AI;

// Segundo ejemplo, en 3D con el NavMesh de Unity.
// Hay que hornear el NavMesh del piso (componente NavMeshSurface del paquete AI Navigation)
// y poner un NavMeshAgent en el enemigo.
public class NavMeshChaser3D : MonoBehaviour
{
    public Transform objetivo;
    public bool seguirObjetivo = true;

    NavMeshAgent agente;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (seguirObjetivo && objetivo != null)
            agente.SetDestination(objetivo.position);

        // clic izquierdo: mandar al agente a ese punto del piso
        if (Input.GetMouseButtonDown(0) && Camera.main != null)
        {
            Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit golpe;
            if (Physics.Raycast(rayo, out golpe))
            {
                seguirObjetivo = false;
                agente.SetDestination(golpe.point);
            }
        }
    }
}
