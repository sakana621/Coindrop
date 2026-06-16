using Mono.Reflection;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Coin_Generate : MonoBehaviour
{
    [SerializeField] GameObject Coin;
    static public int count = 500;
    public TextMeshProUGUI count_text;
    public TextMeshProUGUI gameover;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 300; i++)
        {
            int x = Random.Range(-8, 8);
            int z = Random.Range(-8, 8);
            Instantiate(Coin, new Vector3(x, 3, z), Quaternion.identity);
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        if(count > 0)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                float x = Random.Range(-8.5f, 8.5f);
                float z = Random.Range(-8.5f, 8.5f);
                Instantiate(Coin, new Vector3(x, 3, z), Quaternion.identity);
                count--;
            }
            gameover.gameObject.SetActive(false);
        }
        else
        {
            gameover.gameObject.SetActive(true);
        }
        count_text.text = "coin:" + count;
    }
    private void OnTriggerEnter(Collider other)
    {
        count += 1;
    }
}
