using UnityEngine;

public class PuntoRuta : MonoBehaviour
{
    public int piso;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.2f);
    }
}