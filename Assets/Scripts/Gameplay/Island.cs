using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Island : MonoBehaviour
{
    [SerializeField] private bool m_IsClockwiseRotation = true;
    [SerializeField] private float m_RotationSpeed = 0;

    private float m_Radius = 0;
    private int m_SideModifier = 0;
    private float m_Angle = 0;

    public Island NextIsland = null;

    public float Angle => m_Angle;
    public float Radius => m_Radius;

    private void Awake()
    {
        m_Radius = GetComponent<CircleCollider2D>().radius;
    }

    private void Update()
    {
        m_SideModifier = m_IsClockwiseRotation ? -1 : 1;

        m_Angle += m_SideModifier * m_RotationSpeed * Time.deltaTime;
        m_Angle %= 360;

        transform.rotation = Quaternion.AngleAxis(m_Angle, Vector3.forward);
    }
}
