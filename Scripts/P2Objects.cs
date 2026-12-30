using UnityEngine;
using System.Collections;
 
public class P2Objects : MonoBehaviour {
 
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
            MoveRight();
        }
        if (!bounce) 
        {
            MoveLeft();
        }
        if (transform.position.x >= 30f) 
        {
            bounce = true;
            sr.flipX = false;
        }
        if (transform.position.x <= 0f) 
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