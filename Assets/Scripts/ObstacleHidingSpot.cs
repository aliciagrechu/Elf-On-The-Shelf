using UnityEngine;

public class ObstacleHidingSpot : MonoBehaviour
{
    [SerializeField] private Transform hidePoint;
    public Vector3 HidePosition => hidePoint.position;
}
