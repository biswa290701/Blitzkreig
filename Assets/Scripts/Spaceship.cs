using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spaceship : MonoBehaviour
{
    private float speed = 0.01f;
    private Touch touch;
    public int life = 3;
    public GameObject ExplosionPrefab;
    public Lives li;

    [SerializeField]
    private GameObject Bullet;

    [SerializeField]
    private Transform attackPoint;

    // Start is called before the first frame update
    void Start()
    {
        li = GameObject.FindGameObjectWithTag("Lives").GetComponent<Lives>();
    }

    // Update is called once per frame
    void Update()
    {

        if(Input.touchCount > 0)
        {
            touch = Input.GetTouch(0);
            if(touch.phase == TouchPhase.Moved)
            {
                transform.position = new Vector2(transform.position.x + touch.deltaPosition.x * speed, transform.position.y);
            }
        }

        transform.Translate(Input.GetAxis("Horizontal"), 0, 0);

        Attack();
    }

    void Attack()
    {
        if(Input.GetKeyDown("space"))
        {
            Instantiate(Bullet, attackPoint.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Obstacle")
        {
            life = life - 1;
            li.UpdateLivesText();

        }
        if(life == 0)
        {
            Destroy(gameObject);
            GameObject Boom = Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Destroy(Boom, 0.4f);
        }
    }
}
