using UnityEngine;
using UnityEngine.Events;

public class ScoreKeeper : MonoBehaviour
{
    public UnityEvent<int> onScoreChanged;

    private int score = 0;

    public void AddPoint()
    {
        score += 10;
        onScoreChanged.Invoke(score);
    }
}
