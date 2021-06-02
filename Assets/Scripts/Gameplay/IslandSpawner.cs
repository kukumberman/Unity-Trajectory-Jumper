using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IslandSpawner : MonoBehaviour
{
    [SerializeField] private int m_MaxAngle = 25;
    [SerializeField] private AnimationCurve m_AngleRandomCurve = new AnimationCurve();
    [Space]
    [SerializeField] private int m_StartAmount = 0;
    [SerializeField] private AnimationCurve m_IslandRandomCurve = new AnimationCurve();
    [SerializeField] private Island[] m_IslandPrefabs = null;
    [Space]
    [SerializeField] private LayerMask mask = 0;
    [SerializeField] private int startPointIndex = 0;
    [SerializeField] private PickableItem pickableItemPrefab = null;

    private Trajectory m_Trajectory = null;
    private IslandTrajectory trajectory = null;

    private Island m_Island = null;

    private int m_PreviousIndex = 0;

    private List<Island> m_Islands = new List<Island>();

    private Player m_Player = null;

    private List<Vector2> m_BetweenPoints = new List<Vector2>();

    public List<Island> Islands => m_Islands;

    private void Awake()
    {
        m_Player = FindObjectOfType<Player>();

        m_Island = FindObjectOfType<Island>();

        m_Islands.Add(m_Island);

        m_Trajectory = GetComponent<Trajectory>();
        trajectory = GetComponent<IslandTrajectory>();

        for (int i = 0; i < m_StartAmount; i++)
        {
            Spawn();
        }
    }

    private void OnEnable()
    {
        m_Player.OnIslandArrived += OnIslandPlayerArrived;
    }

    private void OnDisable()
    {
        m_Player.OnIslandArrived -= OnIslandPlayerArrived;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            Spawn();
        }
    }

    private void OnIslandPlayerArrived(Player.OnIslandArrivedEventArgs args)
    {
        if (args.IsFirstTime) return;

        Spawn();
    }

    private void Spawn()
    {
        float angle = GetRandomAngle();
        float length = 10;


        Island prefab = GetRandomPrefab();
        Vector3 position = trajectory.GetNextPosition(m_Island, angle, length, prefab.Radius);
        Island next = Instantiate(prefab, position, Quaternion.identity, transform);
        
        //
        Trajectory.RaycastInfo info = m_Trajectory.RaycastReduce(mask);
        Vector2[] points = m_Trajectory.SubdivPath();
        for (int i = startPointIndex; i < points.Length; i++)
        {
            Vector2 p = points[i];
            Instantiate(pickableItemPrefab, p, Quaternion.identity);
            m_BetweenPoints.Add(p);
        }
        //

        m_Island.NextIsland = next;

        m_Island = next;

        m_Islands.Add(m_Island);
    }

    private float GetRandomAngle()
    {
        float random01 = Random.Range(0f, 1f);
        random01 = m_AngleRandomCurve.Evaluate(random01);

        float angle = random01 * m_MaxAngle;

        bool isNegative = Random.Range(0, 2) == 0;
        if (isNegative) angle = -angle;

        return angle;
    }

    private Island GetRandomPrefab()
    {
        float random01 = Random.Range(0f, 1f);
        random01 = m_IslandRandomCurve.Evaluate(random01);

        int length = m_IslandPrefabs.Length;

        int index = Random.Range(0, length);
        index = Mathf.FloorToInt(random01 * length);
        index %= length;

        if (m_PreviousIndex == index)
        {
            index = (index + 1) % length;
        }

        m_PreviousIndex = index;

        return m_IslandPrefabs[index];
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        for (int i = 0; i < m_BetweenPoints.Count; i++)
        {
            Vector2 p = m_BetweenPoints[i];

            Gizmos.DrawWireSphere(p, 0.3f);
        }
    }
}
