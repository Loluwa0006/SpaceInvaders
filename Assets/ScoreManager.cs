using TMPro;
using UnityEngine;
using UnityEngine.Events;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {set; get; }

    public UnityEvent<int> ScoreChanged = new();

    [SerializeField] TMP_Text scoreDisplay;
    int score = 0;

    public void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
        ScoreChanged.AddListener(OnScoreChanged);
    }

    void OnScoreChanged(int scoreDelta)
    {
        score += scoreDelta;
        scoreDisplay.text = "Score: " + score.ToString();

    }

    private void OnDestroy()
    {
        ScoreChanged.RemoveAllListeners();
    }
}
