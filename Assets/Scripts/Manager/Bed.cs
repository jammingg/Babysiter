using UnityEngine;

public class Bed : MonoBehaviour
{
    [SerializeField] private BabyCounter counter;
    [SerializeField] private ScoreKeeper score;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Baby"))
        {
            counter.Count();
            score.AddPoint();
            Destroy(other.gameObject);
        }
    }
}