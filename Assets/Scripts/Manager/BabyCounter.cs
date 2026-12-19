using UnityEngine;
using UnityEngine.Events;

public class BabyCounter : MonoBehaviour
{
    public UnityEvent<int> onBabyChanged;
    private int numberOfBabyLeft;
    public UnityEvent onGameOver = new();

    private void Start()
    {
        numberOfBabyLeft = GameObject.FindGameObjectsWithTag("Baby").Length;

        onBabyChanged.Invoke(numberOfBabyLeft);
    }

    public void Count()
    {
        numberOfBabyLeft--;
        onBabyChanged.Invoke(numberOfBabyLeft);

        if (numberOfBabyLeft <= 0)
        {
            onGameOver.Invoke();
        }
    }
}