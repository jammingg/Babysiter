using TMPro;
using UnityEngine;

public class BabiesLable : MonoBehaviour
{
    public BabyCounter counter;
    public TMP_Text label;

    private void OnEnable() => counter.onBabyChanged.AddListener(Show);

    private void OnDisable() => counter.onBabyChanged.RemoveListener(Show);

    private void Show(int num) => label.text = $"Babies left: {num}";
}