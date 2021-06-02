using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera m_Camera = null;
    [SerializeField] private float m_SizeOffset = 1;

    [SerializeField] private InterpolatorVector3 m_PositionInterpolator = null;
    [SerializeField] private InterpolatorFloat m_SizeInterpolator = null;

    public Vector2 difference;

    public int mode = 0;
    private Vector3 p1, p2;

    private Player m_Player = null;

    public Camera Camera => m_Camera;

    private void Awake()
    {
        m_Player = FindObjectOfType<Player>();
    }

    private void OnEnable()
    {
        m_Player.OnIslandArrived += OnIslandArrived;
    }

    private void OnDisable()
    {
        m_Player.OnIslandArrived -= OnIslandArrived;
    }

    private void Update()
    {
        if (m_PositionInterpolator.IsActive)
        {
            transform.position = m_PositionInterpolator.CurrentValue;
        }

        if (m_SizeInterpolator.IsActive)
        {
            m_Camera.orthographicSize = m_SizeInterpolator.CurrentValue;
        }
    }

    private void OnIslandArrived(Player.OnIslandArrivedEventArgs args)
    {
        Island a = args.CurrentIsland;
        Island b = args.CurrentIsland.NextIsland;

        bool immediately = args.IsFirstTime;

        SetPosition(a, b, immediately);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(p1, p2);

        float r = 0.2f;

        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(p1, r);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(p2, r);
    }

    public void SetPosition(Island a, Island b, bool immediately)
    {
        SetPosition(a.transform.position, b.transform.position, a.Radius, b.Radius, immediately);
    }

    public void SetPosition(Vector2 a, Vector2 b, float r1, float r2, bool immediately)
    {
        Vector2 dir = a - b;
        
        p1 = a + dir.normalized * r1;
        p2 = b - dir.normalized * r2;

        Vector3 middle = Vector3.Lerp(p1, p2, 0.5f);

        if (immediately)
        {
            transform.position = middle;
        }
        else
        {
            m_PositionInterpolator.Activate(transform.position, middle);
            m_PositionInterpolator.SetCompleteAction(HandleLava);
        }

        difference = p1 - p2;
        difference.x = Mathf.Abs(difference.x);
        difference.y = Mathf.Abs(difference.y);

        float offset = r1 + r2 + m_SizeOffset;

        float ratio = difference.x / difference.y;

        //if (difference.x > difference.y)
        //{
        //    float width = difference.x + offset;
        //    float height = width / m_Camera.aspect;
        //    float size = height * 0.5f;
        //    m_Camera.orthographicSize = size;
        //}
        //else
        //{
        //    float height = difference.y + offset;
        //    float size = height * 0.5f;
        //    m_Camera.orthographicSize = size;
        //}

        float size = 0;

        if (m_Camera.aspect > ratio)
        {
            float height = difference.y + offset;
            size = height * 0.5f;

            mode = 0;
        }
        else
        {
            float width = difference.x + offset;
            float height = width / m_Camera.aspect;
            size = height * 0.5f;

            mode = 1;
        }
        
        if (immediately)
        {
            m_Camera.orthographicSize = size;
        }
        else
        {
            m_SizeInterpolator.Activate(m_Camera.orthographicSize, size);
        }
    }

    private void HandleLava()
    {
        FindObjectOfType<LavaObject>()?.UpdatePosition();
    }
}
