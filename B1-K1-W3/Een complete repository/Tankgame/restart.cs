using UnityEngine;
using UnityEngine.UI;

public class restart : MonoBehaviour
{
    private Button button;
    public SpawnManager spawnmanager;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Restart);
    }

    void Restart()
    {
        spawnmanager.RestartGame();
    }
}
