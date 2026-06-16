using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin_trigger : MonoBehaviour
{
    [SerializeField] GameObject stage;
    [SerializeField] GameObject coin;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        coin.transform.parent = stage.transform;
    }

    private void OnTriggerExit(Collider other)
    {
        transform.DetachChildren();
    }
}
