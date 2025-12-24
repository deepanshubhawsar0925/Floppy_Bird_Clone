using UnityEngine;
using UnityEngine.UI;

public class Score_Count : MonoBehaviour
{
    public SoundManager SM;

    public static int score;

    public Text scoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {   
        if(collision.gameObject.CompareTag("Counter"))
        {
            SM.Play_Point();
            score++;
            scoreText.text = score.ToString();
        }
    }
}
