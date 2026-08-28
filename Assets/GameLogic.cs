using UnityEngine;

public class GameLogic : MonoBehaviour
{
    public enum GameMode
    {
        SinglePlayer = 0,
        Engine = 1,
        BoardEdit = 2,
    }


















    public static GameLogic Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

}
