using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Count_Coin : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    int count = 0;
    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        count++;
        text.text = count.ToString();
    }
}
