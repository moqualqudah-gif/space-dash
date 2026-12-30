using UnityEngine;
using System.Collections;
 
public class P1Objects : MonoBehaviour {
 
    public float speed = 5f;
    bool bounce = true;
    private SpriteRenderer sr;
 
    // Use this for initialization
    void Start() {
        sr = GetComponent<SpriteRenderer>();
    }
 
    // Update is called once per frame
    void Update() 
    {
        if (bounce) 
        {
            MoveLeft();
        }
        if (!bounce) 
        {
            MoveRight();
        }
        if (transform.position.x >= 0f) 
        {
            bounce = true;
            sr.flipX = false;
        }
        if (transform.position.x <= -30f) 
        {
            bounce = false;
            sr.flipX = true;
        }
    }
 
    void MoveRight() {
        transform.Translate(speed*Time.deltaTime,0,0);
    }

    void MoveLeft() {
        transform.Translate(-speed*Time.deltaTime,0,0);

    }
}