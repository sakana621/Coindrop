using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Rank_score : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI rank1;
    [SerializeField] TextMeshProUGUI rank2;
    [SerializeField] TextMeshProUGUI rank3;
    static int score1;
    static int score2;
    static int score3;
    // Start is called before the first frame update
    void Start()
    {
        rank1.text = "Score:" + score1;
        rank2.text = "Score:" + score2;
        rank3.text = "Score:" + score3;

        if (Coin_Generate.count >= score1)
        {
            score3 = score2;
            score2 = score1;
            score1 = Coin_Generate.count;
            rank1.text = "Score:" + score1;
            rank2.text = "Score:" + score2;
            rank3.text = "Score:" + score3;
        }
        else if (Coin_Generate.count >= score2)
        {
            score3 = score2;
            score2 = Coin_Generate.count;
            rank1.text = "Score:" + score1;
            rank2.text = "Score:" + score2;
            rank3.text = "Score:" + score3;
        }
        else if (Coin_Generate.count >= score3)
        {
            score3 = Coin_Generate.count;
            rank1.text = "Score:" + score1;
            rank2.text = "Score:" + score2;
            rank3.text = "Score:" + score3;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
