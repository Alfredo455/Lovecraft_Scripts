using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatReco : MonoBehaviour
{
    [SerializeField] private Transform desde;
    [SerializeField] private Transform hasta;
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(desde.position, hasta.position);
        Gizmos.DrawWireSphere(desde.position, 0.1f);
        Gizmos.DrawWireSphere(hasta.position, 0.1f);
    }
}
