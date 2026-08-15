using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    public int Health;
    public Image[] lives;

    // Start is called before the first frame update
    void Start()
    {
        UpdateHealth();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHealth()
    {
        for(int i=0; i<lives.Length; i++)
        {
            if(i<Health)
            {
                lives[i].color = Color.red;
            }
            else
            {
                lives[i].color = Color.black;
            }
        }
    }
}
