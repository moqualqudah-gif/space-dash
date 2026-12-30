using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collision : MonoBehaviour
{
    Vector2 originalPos;
    private List<Collider2D> ignored = new List<Collider2D>();

    void Start()
    {
        originalPos = transform.position;
    }

    void OnTriggerEnter2D (Collider2D hit)
    {
        if(hit.gameObject.CompareTag("Respawn"))
        {
            if (GetComponent<PController>().invincible)
            {
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), hit.GetComponent<Collider2D>(), true);
                ignored.Add(hit);
            } else
            {
                transform.position = originalPos;
                Debug.Log("respawn");
            }
            
        }

        else if (hit.gameObject.CompareTag("LeftWall"))
        {
            transform.position = originalPos;
            Debug.Log("star hits left wall");
        }

        else if (hit.gameObject.CompareTag("RightWall"))
        {
            Debug.Log("star hits right wall");
            transform.position = originalPos;
        }
    }
}
