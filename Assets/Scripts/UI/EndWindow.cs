using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndWindow : MonoBehaviour
{
    [SerializeField] private GameObject m_Content = null;

    private DungeonAdventure m_Game = null;

    private void Awake()
    {
        m_Game = FindObjectOfType<DungeonAdventure>();

        m_Content.SetActive(false);
    }

    private void OnEnable()
    {
        m_Game.OnGameEnded += OnGameEnded;
    }

    private void OnDisable()
    {
        m_Game.OnGameEnded -= OnGameEnded;
    }

    private void OnGameEnded(DungeonAdventure.OnGameEndedEventArgs args)
    {
        m_Content.SetActive(true);
    }

    public void Restart()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();

        UnityEngine.SceneManagement.SceneManager.LoadScene(scene.name);
    }
}
