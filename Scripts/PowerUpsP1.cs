using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpsP1 : MonoBehaviour
{

    public AudioSource[] speed;
    private GameObject p1;
    private GameObject p2;

    // Start is called before the first frame update
    void Start()
    {
        p1 = GameObject.FindWithTag("P1");
        p2 = GameObject.FindWithTag("P2");
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "SpeedBuff")
        {
            speed[0].Play();
            p1.GetComponent<PController>().swingSpeed = 60f; 
            Destroy(collision.gameObject, 0f);
            Invoke("SlowDown", 8f);
        }
        if (collision.gameObject.tag == "SpeedDebuff")
        {
            speed[0].Play();
            p2.GetComponent<PController>().swingSpeed = 10f;
            Destroy(collision.gameObject, 0f);
            Invoke("SlowDownOther", 8f);
        }

        if (collision.gameObject.tag == "Magnet")
        {
            speed[0].Play();
            p1.GetComponent<PController>().Magnet = true;
            Destroy(collision.gameObject, 0f);
            Invoke("SlowDown", 8f);
        }

        if (collision.gameObject.tag == "Invincible")
        {
            speed[0].Play();
            p1.GetComponent<PController>().invincible = true;

            Destroy(collision.gameObject, 0f);
            Invoke("UnInvincible", 5f);
        }
    }

    void UnInvincible()
    {
        Debug.Log("Check");
        p1.GetComponent<PController>().invincible = false;
        p1.GetComponent<PController>().StopInvincible();
        GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);

    }

    void SlowDown()
    {
        p1.GetComponent<PController>().swingSpeed = 20f; 
    }

    void SlowDownOther()
    {
        p2.GetComponent<PController>().swingSpeed = 20f; 
    }
}
