using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Game_Start : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void GoTitle()
    {
        SceneManager.LoadScene("Title");
    }
    public void NewGame()
    {
        SceneManager.LoadScene("SampleScene");
        Coin_Generate.count = 300;
    }
}
