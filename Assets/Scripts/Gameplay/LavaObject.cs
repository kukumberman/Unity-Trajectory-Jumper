using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaObject : MonoBehaviour
{
    [SerializeField] private float m_Speed = 5;

    private CameraController m_CameraController = null;

    private Player m_Player = null;

    private void Awake()
    {
        m_CameraController = FindObjectOfType<CameraController>();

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

    private void OnIslandArrived(Player.OnIslandArrivedEventArgs args)
    {
        //if (args.IsFirstTime)
        //{
        //    UpdatePosition();
        //}
    }

    private void Update()
    {
        Vector2 pos = transform.position;
        pos = Vector2.MoveTowards(pos, pos + Vector2.up, m_Speed * Time.deltaTime);
        pos.x = m_CameraController.transform.position.x;

        transform.position = pos;
    }

    public void UpdatePosition()
    {
        Vector3 pos = m_CameraController.Camera.ViewportToWorldPoint(Vector3.right * 0.5f);

        transform.position = pos;
    }
}
