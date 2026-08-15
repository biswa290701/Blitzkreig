using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Lives : MonoBehaviour
{
    Text LivesText;
    public static int lives = 3;

    // Start is called before the first frame update
    void Start()
    {
        LivesText = GetComponent<Text>();
        LivesText.text = lives.ToString();
    }

    public void UpdateLivesText()
    {
        lives -= 1;
        LivesText.text = lives.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }
}