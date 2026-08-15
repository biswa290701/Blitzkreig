using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameScore : MonoBehaviour
{
    Text ScoreText;
    public static int score = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        ScoreText = GetComponent<Text>();
        ScoreText.text = score.ToString();
    }

    public void UpdateScoreText()
    {
        score += 10;
        ScoreText.text = score.ToString();
    }

    public void UpdateScore()
    {
        score += 30;
        ScoreText.text = score.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
