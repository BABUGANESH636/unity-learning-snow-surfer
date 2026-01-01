using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;


public class UI_Manager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _scoreText;
   
    private int score = 0;

   

    public void AddScore(int scoreValue)
    {
        score += scoreValue;
        _scoreText.text = "Score: " + score.ToString();
    }

    

    


}
