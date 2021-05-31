using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IslandTrajectory : MonoBehaviour
{
    [SerializeField] private Island m_Island = null;
    [SerializeField] private float m_NextRadius = 3;
    [Space]
    [SerializeField] private float m_Angle = 0;
    [SerializeField] private float m_ForceAmount = 5;
    [SerializeField] private float m_Length = 20;
    //[Space]
    //[SerializeField] private LayerMask m_IslandMask = 0;

    private Trajectory m_Trajectory = null;
    private CameraController m_Camera = null;

    private Vector3 a = Vector3.zero;
    private Vector3 b = Vector3.zero;

    private void Awake()
    {
        m_Trajectory = GetComponent<Trajectory>();
        m_Camera = FindObjectOfType<CameraController>();
    }

    private void Update()
    {
        //GetNextPosition(m_Island, m_Angle, m_Length, m_NextRadius);

        //m_Camera.SetPosition(m_Island.transform.position, b, m_Island.Radius, m_NextRadius);
    }

    public Vector3 GetNextPosition(Island island, float angle, float length, float desiredRadius)
    {
        angle = angle * Mathf.Deg2Rad;
        Vector2 force = Vector2.zero;
        force.x = Mathf.Sin(angle);
        force.y = Mathf.Cos(angle);
        force *= m_ForceAmount;

        float radius = island.Radius + 0.01f;

        Vector2 islandPosition = island.transform.position;
        Vector2 point = Vector2.zero;
        point.x = Mathf.Sin(angle) * radius;
        point.y = Mathf.Cos(angle) * radius;

        m_Trajectory.CalculatePoints(islandPosition + point, force);

        float percentage01 = length / m_Trajectory.GetLength();
        a = m_Trajectory.Evaluate(percentage01, out var temp);

        percentage01 = (length + desiredRadius * 2) / m_Trajectory.GetLength();
        b = m_Trajectory.Evaluate(percentage01, out temp);

        return b;
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(a, m_NextRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(b, m_NextRadius);
    }
}
