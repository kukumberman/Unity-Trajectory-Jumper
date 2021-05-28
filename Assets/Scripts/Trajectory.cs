using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trajectory : MonoBehaviour
{
    [SerializeField] private int m_Count = 10;
    [SerializeField] private float m_Step = 0.1f;
    [SerializeField] private float m_GravityMultiplier = 1;
    [SerializeField] private float m_Spacing = 1;
    [Space]
    [SerializeField, Range(0, 1)] private float m_TimeRange = 0;

    private List<Vector2> m_Points = new List<Vector2>();

    private Vector2[] m_TrajectoryPoints = null;

    public void CalculatePoints(Vector2 force)
    {
        m_Points.Clear();

        m_Points.Add(transform.position);

        Vector2 gravity = Physics2D.gravity * m_GravityMultiplier;

        for (int i = 1; i < m_Count; i++)
        {
            float t = i * m_Step;

            Vector2 point = m_Points[0] + force * t + gravity * Mathf.Pow(t, 2) * 0.5f;

            m_Points.Add(point);
        }

        //m_TrajectoryPoints = SubdivPath(m_Points.ToArray(), m_Spacing);
    }

    public bool RaycastReduce(LayerMask layerMask, out Transform island)
    {
        bool isReduced = false;
        island = null;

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
                isReduced = true;
                island = hit.transform;
                break;
            }
        }

        m_Points.Clear();
        m_Points.AddRange(points);

        return isReduced;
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

        float[] percentages = new float[points.Length];

        float temp = 0;

        for (int i = 0; i < percentages.Length - 1; i++)
        {
            Vector3 a = points[i];
            Vector3 b = points[i + 1];
            percentages[i] = temp / d;
            temp += (b - a).magnitude;
        }

        percentages[percentages.Length - 1] = temp / d;

        int prevIndex = 0, nextIndex = 0;

        for (int i = 0; i < percentages.Length - 1; i++)
        {
            float next = percentages[i + 1];

            if (t <= next)
            {
                prevIndex = i;
                nextIndex = i + 1;

                break;
            }
        }

        Vector3 p1 = points[prevIndex];
        Vector3 p2 = points[nextIndex];

        float _a = percentages[prevIndex];
        float _b = percentages[nextIndex];

        float time = Mathf.InverseLerp(_a, _b, t);
        //time = (t - _a) / (_b - _a);

        Vector3 result = Vector3.Lerp(p1, p2, time);

        nextPointOnPath = p2;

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
        Gizmos.color = Color.white;

        Vector2[] array = m_Points.ToArray();

        DrawPoints(array);
        DrawLines(array);

        Gizmos.color = Color.red;

        Vector3 a = Evaluate(m_TimeRange, out var p);
        Gizmos.DrawWireSphere(a, 0.2f);

        //for (int i = 0; i < m_TrajectoryPoints.Length; i++)
        //{
        //    Gizmos.DrawWireSphere(m_TrajectoryPoints[i], m_Spacing * 0.5f);
        //}
    }
}
