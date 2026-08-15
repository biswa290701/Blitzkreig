using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle2 : MonoBehaviour
{
    public float speed = 1f;
    public GameObject ExplosionPrefab;
    public int life = 3;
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
        if (collision.tag == "Bullet")
        {
            life = life - 1;
        }
        if (life == 0)
        {
            Destroy(gameObject);
            GameObject Boom = Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Destroy(Boom, 0.4f);
            gs.UpdateScore();
        }
    }
}
