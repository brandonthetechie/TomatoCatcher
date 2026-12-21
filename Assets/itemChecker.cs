using UnityEngine;
using UnityEngine.UI;

public class itemChecker : MonoBehaviour
{

    // наш счет (цифры)
    public int score;
    public GameObject ScoreObject;
    private Text scoreText;

    void Start()
    {
        if (ScoreObject != null)
        {
            scoreText = ScoreObject.GetComponent<Text>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        // ПРАВИЛО 1: Мы поймали ХОРОШИЙ предмет (Помидор)?
        if (other.gameObject.tag == "Good")
        {
            // плюс 10 очков!
            score = score + 10;
            if (scoreText != null) { scoreText.text = score.ToString(); }
            Destroy(other.gameObject);
        }

        // ПРАВИЛО 2: ОШИБКА! Мы поймали ПЛОХОЙ предмет (Бомба)?
        else if (other.gameObject.tag == "Bad")
        {
            // МИНУС 10 ОЧКОВ штрафа!
            score = score - 10;
            if (scoreText != null) { scoreText.text = score.ToString(); }
            Destroy(other.gameObject);
        }
    }
}
