using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    public ScoreKeeper scoreKeeper;
    public int Points = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collider)
    {
        // Add to score
        scoreKeeper.AddScore(Points);
        Destroy(collider.gameObject);
    }
}
