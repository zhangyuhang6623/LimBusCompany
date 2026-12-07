using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(PolygonCollider2D))]
public class ColiiderManager : MonoBehaviour
{
    public PolygonCollider2D polygonCollider2D;
    public UnityEvent<PolygonCollider2D> colliderChange;

    private void OnEnable()
    {
        polygonCollider2D.enabled = false;
    }
    public void ColliderEable()
    {
        polygonCollider2D.enabled = true;
        colliderChange?.Invoke(polygonCollider2D);
        Debug.Log("Colider Eable");
    }
    public void ColliderDisable()
    {
        polygonCollider2D.enabled = false;
        Debug.Log("Colider Disable");
    }
}
