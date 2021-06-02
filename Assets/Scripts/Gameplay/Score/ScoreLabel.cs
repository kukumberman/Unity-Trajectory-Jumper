using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreLabel : MonoBehaviour
{
    [SerializeField] private Text m_Label = null;

    private ScoreHandler m_ScoreHandler = null;

    private void Awake()
    {
        m_ScoreHandler = FindObjectOfType<ScoreHandler>();
    }

    private void OnEnable()
    {
        m_ScoreHandler.OnGameplayScoreChanged += OnGameplayScoreChanged;
    }

    private void OnDisable()
    {
        m_ScoreHandler.OnGameplayScoreChanged -= OnGameplayScoreChanged;
    }

    private void OnGameplayScoreChanged(int value)
    {
        m_Label.text = $"{value}";
    }
}
