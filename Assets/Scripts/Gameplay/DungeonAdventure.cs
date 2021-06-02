using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class DungeonAdventure : MonoBehaviour
{
    public enum EndReason
    {
        LavaCollision,
        BadTrajectory
    }

    public class OnGameEndedEventArgs
    {
        public EndReason Reason { get; }

        public OnGameEndedEventArgs(EndReason reason)
        {
            Reason = reason;
        }
    }

    public event Action<OnGameEndedEventArgs> OnGameEnded = null;

    private Player m_Player = null;

    private void Awake()
    {
        m_Player = FindObjectOfType<Player>();
    }

    private void OnEnable()
    {
        m_Player.OnTrajectoryCalculated += OnTrajectoryCalculated;

        m_Player.CollisionHandler.OnLavaCollision += OnLavaCollision;
    }

    private void OnDisable()
    {
        m_Player.OnTrajectoryCalculated -= OnTrajectoryCalculated;

        m_Player.CollisionHandler.OnLavaCollision -= OnLavaCollision;
    }

    private void OnTrajectoryCalculated(Player.OnTrajectoryCalculatedEventArgs args)
    {
        if (!args.Info.Success)
        {
            OnGameEnded?.Invoke(new OnGameEndedEventArgs(EndReason.BadTrajectory));
        }
    }

    private void OnLavaCollision()
    {
        OnGameEnded?.Invoke(new OnGameEndedEventArgs(EndReason.LavaCollision));
    }
}
