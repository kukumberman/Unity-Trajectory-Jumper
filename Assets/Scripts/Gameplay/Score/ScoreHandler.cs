using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    public event Action<int> OnGameplayScoreChanged = null;

    public event Action<int> OnMaxScoreChanged = null;

    [SerializeField] private int m_MaxScore = 0;

    private Player m_Player = null;

    private int m_GameplayScore = 0;

    private void Awake()
    {
        m_Player = FindObjectOfType<Player>();
    }

    private void Start()
    {
        OnGameplayScoreChanged?.Invoke(m_GameplayScore);

        OnMaxScoreChanged?.Invoke(m_MaxScore);
    }

    private void OnEnable()
    {
        m_Player.OnIslandArrived += OnIslandArrived;

        m_Player.CollisionHandler.OnLavaCollision += OnLavaCollision;
    }

    private void OnDisable()
    {
        m_Player.OnIslandArrived -= OnIslandArrived;

        m_Player.CollisionHandler.OnLavaCollision -= OnLavaCollision;
    }

    private void OnLavaCollision()
    {
        //todo

        if (m_GameplayScore > m_MaxScore)
        {
            m_MaxScore = m_GameplayScore;

            OnMaxScoreChanged?.Invoke(m_MaxScore);

            Debug.Log("max score");
        }
    }

    private void OnIslandArrived(Player.OnIslandArrivedEventArgs args)
    {
        if (args.IsFirstTime) return;

        m_GameplayScore += 1;

        OnGameplayScoreChanged?.Invoke(m_GameplayScore);
    }
}
