using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    private Button button;
    public SpawnManager spawnmanager;
    public AudioClip pressSound;
    public int difficulty;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(SetDifficulty);
    }

    void SetDifficulty()
    {
        AudioSource.PlayClipAtPoint(pressSound, Camera.main.transform.position, 5.0f);
        spawnmanager.StartGame(difficulty);
    }
}
