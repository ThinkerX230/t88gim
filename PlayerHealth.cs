using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public Scrollbar sb;

    // Start is called before the first frame update
    void Start()
    {
        sb.size = 1;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            sb.size -= 0.05f;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}