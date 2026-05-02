using UnityEngine;

public class EnemyPath : MonoBehaviour
{
    public Transform[] Waypoints;

    public Vector3 GetWaypoint(int index) => Waypoints[index].position;
    public int Count => Waypoints != null ? Waypoints.Length : 0;
}
