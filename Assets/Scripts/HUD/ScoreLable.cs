using TMPro;
using UnityEngine;

public class ScoreLabel : MonoBehaviour
{
    public ScoreKeeper keeper;
    public TMP_Text label;

    private void OnEnable() => keeper.onScoreChanged.AddListener(Show);

    private void OnDisable() => keeper.onScoreChanged.RemoveListener(Show);

    private void Show(int score) => label.text = $"Score: {score}";
}