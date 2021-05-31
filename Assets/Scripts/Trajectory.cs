using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trajectory : MonoBehaviour
{
    public class RaycastInfo
    {
        public bool Success { get; set; }
        public GameObject GameObject { get; set; }
        public Vector3 Point { get; set; }
    }

    public class Point
    {
        public Vector2 Position { get; }
        public float Percentage01 { get; }
        public float Length { get; }

        public Point(Vector2 position, float percentage01, float length)
        {
            Position = position;
            Percentage01 = percentage01;
            Length = length;
        }
    }

    [SerializeField] private int m_Count = 10;
    [SerializeField] private float m_Step = 0.1f;
    [SerializeField] private float m_GravityMultiplier = 1;
    [Space]
    [SerializeField] private bool m_Subdivide = false;
    [SerializeField] private float m_Spacing = 1;
    [Space]
    [SerializeField, Range(0, 1)] private float m_TimeRange = 0;
    [SerializeField] private bool m_DrawGizmo = true;

    private List<Vector2> m_Points = new List<Vector2>();

    private List<Point> m_TracjetoryPoints = new List<Point>();

    public void CalculatePoints(Vector2 origin, Vector2 force)
    {
        m_Points.Clear();

        m_Points.Add(origin);

        Vector2 gravity = Physics2D.gravity * m_GravityMultiplier;

        for (int i = 1; i < m_Count; i++)
        {
            float t = i * m_Step;

            Vector2 point = origin + force * t + gravity * Mathf.Pow(t, 2) * 0.5f;

            m_Points.Add(point);
        }

        if (m_Subdivide)
        {
            Vector2[] points = SubdivPath(m_Points.ToArray(), m_Spacing);
            m_Points.Clear();
            m_Points.AddRange(points);
        }
    }

    public RaycastInfo RaycastReduce(LayerMask layerMask)
    {
        RaycastInfo info = new RaycastInfo();

        List<Vector2> points = new List<Vector2>();

        for (int i = 0, length = m_Points.Count; i < length - 1; i++)
        {
            Vector2 origin = m_Points[i];
            Vector2 direction = m_Points[i + 1] - origin;
            float distance = direction.magnitude;
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, distance, layerMask);

            points.Add(origin);

            if (hit.collider)
            {
                points.Add(hit.point);
                info.Success = true;
                info.GameObject = hit.transform.gameObject;
                info.Point = hit.point;

                break;
            }
        }

        m_Points.Clear();
        m_Points.AddRange(points);

        return info;
    }

    public float GetLength()
    {
        return GetLength(m_Points.ToArray());
    }

    private float GetLength(Vector2[] points)
    {
        float d = 0;

        for (int i = 0; i < points.Length - 1; i++)
        {
            Vector3 a = points[i];
            Vector3 b = points[i + 1];
            d += (b - a).magnitude;
        }

        return d;
    }

    public Vector2[] SubdivPath()
    {
        return SubdivPath(m_Points.ToArray(), m_Spacing);
    }

    private Vector2[] SubdivPath(Vector2[] points, float spacing)
    {
        float d = GetLength(points);

        int count = Mathf.RoundToInt(d / spacing);

        return SubdivPath(points, count);
    }

    private Vector2[] SubdivPath(Vector2[] points, int count)
    {
        Vector2[] result = new Vector2[count];

        float stepSize = 1f / count;

        for (int i = 0; i < count; i++)
        {
            float t = i * stepSize;
            Vector2 evaluated = Evaluate(points, t, out var p);
            result[i] = evaluated;
        }

        return result;
    }

    private Vector3 Evaluate(Vector2[] points, float t, out Vector3 nextPointOnPath)
    {
        t = Mathf.Clamp01(t);

        nextPointOnPath = Vector3.zero;

        // error
        if (points.Length == 0) return Vector3.zero;

        float d = GetLength(points);

        float temp = 0;

        m_TracjetoryPoints.Clear();

        for (int i = 0; i < points.Length - 1; i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[i + 1];
            float percentage01 = temp / d;

            Point p = new Point(a, percentage01, temp);
            m_TracjetoryPoints.Add(p);

            temp += (b - a).magnitude;
        }

        // last point
        m_TracjetoryPoints.Add(new Point(points[points.Length - 1], 1, d));

        int prevIndex = 0, nextIndex = 0;

        for (int i = 0; i < m_TracjetoryPoints.Count - 1; i++)
        {
            Point next = m_TracjetoryPoints[i + 1];

            if (t <= next.Percentage01)
            {
                prevIndex = i;
                nextIndex = i + 1;

                break;
            }
        }

        Point p1 = m_TracjetoryPoints[prevIndex];
        Point p2 = m_TracjetoryPoints[nextIndex];

        float time = Mathf.InverseLerp(p1.Percentage01, p2.Percentage01, t);
        //time = (t - a) / (b - a);

        Vector3 result = Vector3.Lerp(p1.Position, p2.Position, time);

        nextPointOnPath = p2.Position;

        return result;
    }

    public Vector3 Evaluate(float t, out Vector3 nextPointOnPath)
    {
        return Evaluate(m_Points.ToArray(), t, out nextPointOnPath);
    }

    //

    private void DrawPoints(Vector2[] points)
    {
        for (int i = 0; i < points.Length; i++)
        {
            Gizmos.DrawWireSphere(points[i], 0.1f);
        }
    }

    private void DrawLines(Vector2[] points)
    {
        for (int i = 0; i < points.Length - 1; i++)
        {
            Gizmos.DrawLine(points[i], points[i + 1]);
        }
    }

    private void OnDrawGizmos()
    {
        if (!m_DrawGizmo) return;

        Gizmos.color = Color.white;

        Vector2[] array = m_Points.ToArray();

        DrawPoints(array);
        DrawLines(array);

        Gizmos.color = Color.red;

        Vector3 a = Evaluate(m_TimeRange, out var p);
        Gizmos.DrawWireSphere(a, 0.2f);
    }
}
