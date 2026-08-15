using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle1 : MonoBehaviour
{
    public float speed = 100f;
    public GameObject ExplosionPrefab;
    public GameScore gs;

    // Start is called before the first frame update
    void Start()
    {
        gs = GameObject.FindGameObjectWithTag("GameScore").GetComponent<GameScore>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.down * speed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Bullet")
        {
            
            Destroy(gameObject);
            GameObject Boom = Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Destroy(Boom, 0.4f);
            gs.UpdateScoreText();
        }
        //if (collision.tag == "Bullet")
        //{
            
        //}
    }
}
