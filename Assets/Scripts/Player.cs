using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float m_MoveSpeed = 5;
    [SerializeField] private Trajectory m_Trajectory = null;
    [SerializeField] private float m_Force = 1;
    [SerializeField] private LayerMask m_ObstacleMask = 0;

    private bool m_IsMoving = false;

    private float m_IncrementSpeed = 0;
    private float m_Percentage01 = 0;

    private Island m_CurrentIsland = null;

    private Transform trajectoryIsland = null;
    private bool hasNextIsland = false;

    private float angleOffset = 0;

    private void Start()
    {
        m_CurrentIsland = FindObjectOfType<Island>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            HandleJump();
        }

        if (m_IsMoving)
        {
            HandleMoving();
        }
        else
        {
            CalculateTrajectory();
            HandleIsland();
        }
    }

    private void HandleJump()
    {
        if (m_IsMoving) return;

        // s = v * t;
        // s = path distance; v = speed; t = time;

        float s = m_Trajectory.GetLength();
        float t = s / m_MoveSpeed;
        m_IncrementSpeed = 1 / t;

        m_Percentage01 = 0;
        m_IsMoving = true;
    }

    private void HandleMoving()
    {
        m_Percentage01 += m_IncrementSpeed * Time.deltaTime;

        Vector3 point = m_Trajectory.Evaluate(m_Percentage01, out Vector3 next);

        Vector3 dir = next - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle - 90, Vector3.forward);

        transform.position = point;

        if (m_Percentage01 >= 1)
        {
            m_IsMoving = false;

            if (hasNextIsland)
            {
                m_CurrentIsland = trajectoryIsland.GetComponent<Island>();

                Vector3 p1 = trajectoryIsland.position;

                Vector3 direction = point - p1;
                angleOffset = Vector3.SignedAngle(direction, trajectoryIsland.up, Vector3.forward);
            }
        }
    }

    private void CalculateTrajectory()
    {
        Vector3 force = transform.up * m_Force;
        m_Trajectory.CalculatePoints(force);
        hasNextIsland = m_Trajectory.RaycastReduce(m_ObstacleMask, out trajectoryIsland);
    }

    private void HandleIsland()
    {
        // apply position

        float angle = (-m_CurrentIsland.Angle + angleOffset) * Mathf.Deg2Rad;
        float radius = m_CurrentIsland.Radius + 0.01f;

        Vector3 position = Vector3.zero;
        position.x = Mathf.Sin(angle) * radius;
        position.y = Mathf.Cos(angle) * radius;

        transform.position = position + m_CurrentIsland.transform.position;

        // apply rotation

        angle = m_CurrentIsland.Angle - angleOffset;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
