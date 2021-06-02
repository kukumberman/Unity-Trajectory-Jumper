using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public class OnIslandArrivedEventArgs
    {
        public Island CurrentIsland { get; }
        public bool IsFirstTime { get; }

        public OnIslandArrivedEventArgs(Island currentIsland, bool firstTime)
        {
            CurrentIsland = currentIsland;
            IsFirstTime = firstTime;
        }
    }

    public class OnTrajectoryCalculatedEventArgs
    {
        public Trajectory.RaycastInfo Info { get; }

        public OnTrajectoryCalculatedEventArgs(Trajectory.RaycastInfo info)
        {
            Info = info;
        }
    }

    public event Action<OnIslandArrivedEventArgs> OnIslandArrived = null;
    public event Action<OnTrajectoryCalculatedEventArgs> OnTrajectoryCalculated = null;

    [SerializeField] private KeyCode m_JumpKey = KeyCode.Mouse1;
    [SerializeField] private float m_MoveSpeed = 5;
    [SerializeField] private float m_Force = 1;
    [SerializeField] private LayerMask m_ObstacleMask = 0;
    [SerializeField] private Island m_CurrentIsland = null;

    [Header("Components")]
    [SerializeField] private PlayerCollision m_CollisionHandler = null;

    private Trajectory m_Trajectory = null;

    private bool m_IsMoving = false;

    private float m_IncrementSpeed = 0;
    private float m_Percentage01 = 0;

    private Trajectory.RaycastInfo trajectoryInfo = null;

    private float angleOffset = 0;

    public PlayerCollision CollisionHandler => m_CollisionHandler;

    private void Awake()
    {
        m_Trajectory = GetComponent<Trajectory>();
    }

    private void Start()
    {
        OnIslandArrived?.Invoke(new OnIslandArrivedEventArgs(m_CurrentIsland, true));
    }

    private void Update()
    {
        if (Input.GetKeyDown(m_JumpKey) || Input.GetKeyDown(KeyCode.Mouse0))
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

        CalculateTrajectory();

        OnTrajectoryCalculated?.Invoke(new OnTrajectoryCalculatedEventArgs(trajectoryInfo));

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

            HandleArriving();
        }
    }

    private void HandleArriving()
    {
        if (trajectoryInfo.Success)
        {
            Transform island = trajectoryInfo.GameObject.transform;

            m_CurrentIsland = island.GetComponent<Island>();

            Vector3 direction = trajectoryInfo.Point - island.position;
            angleOffset = Vector3.SignedAngle(direction, island.up, Vector3.forward);

            OnIslandArrived?.Invoke(new OnIslandArrivedEventArgs(m_CurrentIsland, false));
        }
    }

    private void CalculateTrajectory()
    {
        Vector3 force = transform.up * m_Force;
        m_Trajectory.CalculatePoints(transform.position, force);
        trajectoryInfo = m_Trajectory.RaycastReduce(m_ObstacleMask);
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
