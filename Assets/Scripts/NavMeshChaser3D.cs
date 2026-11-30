using UnityEngine;
using UnityEngine.AI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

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
        Vector2 pantalla;
        if (!ClicIzquierdo(out pantalla) || Camera.main == null) return;

        Ray rayo = Camera.main.ScreenPointToRay(pantalla);
        RaycastHit golpe;
        if (Physics.Raycast(rayo, out golpe))
        {
            seguirObjetivo = false;
            agente.SetDestination(golpe.point);
        }
    }

    bool ClicIzquierdo(out Vector2 posicion)
    {
#if ENABLE_INPUT_SYSTEM
        posicion = Vector2.zero;
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return false;
        posicion = Mouse.current.position.ReadValue();
        return true;
#else
        posicion = Input.mousePosition;
        return Input.GetMouseButtonDown(0);
#endif
    }
}
