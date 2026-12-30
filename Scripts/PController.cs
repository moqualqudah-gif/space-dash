using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class PController : MonoBehaviour
{
    public static PController instance;

    Rigidbody2D rb2d;
    GameObject[] obstacle;
    public GameObject[] points;
    public GameObject[] P1Points;
    public GameObject[] P2Points;

    public string tag;
    public string player;

    public static int p1Points = 0;
    public static int p2Points = 0;
    public static int thisPoints = 0;

    public GameObject line;
    public GameObject fire;
    public GameObject explosion;

    private bool swingClockwise;
    public float swingSpeed = 20f;
    private float leftAngle = -0.3f;
    private float rightAngle = 0.3f;

    private bool readyToLaunch;
    public float launchSpeed = 15f;
    public KeyCode launch;

    private Vector2 originalPos;
    public KeyCode restart;
    private List<Collider2D> ignored = new List<Collider2D>();

    public bool invincible = false;
    public Vector2 LastPosition;
    public bool Magnet;

    public AudioSource star;
    public AudioSource doublestar;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        // Get position at the start of the level
        originalPos = transform.position;
        Magnet = false;

        // Hide star points
        foreach (GameObject s in points)
        {
            s.GetComponent<Renderer>().enabled = false;
        }

        // Get list of all line obstacles
        obstacle = GameObject.FindGameObjectsWithTag(tag);

        SetUp();
    }

    private void SetUp()
    {
        rb2d = GetComponent<Rigidbody2D>();
        swingClockwise = true;
        readyToLaunch = true;

        // Unfreeze z so the rocket can swing
        rb2d.constraints = RigidbodyConstraints2D.None;

        // Show line, hide engine fire and explosion effect
        line.GetComponent<Renderer>().enabled = true;
        fire.GetComponent<Renderer>().enabled = false;
        explosion.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (player == "P1")
        {
            // Show stars accumulated from previous levels
            for (int i = 0; i < p1Points; i++)
            {
                foreach (GameObject s in points)
                {
                    points[i].GetComponent<Renderer>().enabled = true;
                }
            }
        }

        if (player == "P2")
        {
            // Show stars accumulated from previous levels
            for (int i = 0; i < p2Points; i++)
            {
                foreach (GameObject s in points)
                {
                    points[i].GetComponent<Renderer>().enabled = true;
                }
            }
        }

        if (readyToLaunch)
        {
            PendulumMove();

            if (Input.GetKey(launch))
            {
                Launch(transform.rotation.z);
            }
        }

        if (invincible)
        {
            GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, .5f);
        }

        if (Input.GetKey(restart))
        {
            Restart();
        }

        StarMagnet();

    }

    // Activate all obstacles
    void ActObj()
    {
        foreach (GameObject o in obstacle)
        {
            o.SetActive(true);
        }
    }

    // Deactivate all obstacles, which will be reactivated on collision
    void DeactObj()
    {
        foreach (GameObject o in obstacle)
        {
            o.SetActive(false);
        }
    }

    //public void ActivateInvincible()
    //{
    //  foreach (GameObject o in r_obstacles)
    //{
    //  Physics2D.IgnoreCollision(GetComponent<Collider2D>(), o.GetComponent<Collider2D>());
    //}

    // }

    private void Restart()
    {
        // Return to original posiiton at the beginning of the level
        transform.position = originalPos;

        // Activate all line obstacles, including the bottom one to stop force
        ActObj();

        // Hide explode effect, show rocket
        explosion.SetActive(false);
        rb2d.GetComponent<Renderer> ().enabled = true;
        line.GetComponent<Renderer> ().enabled = true;
        fire.GetComponent<Renderer> ().enabled = false;
    }

    private void SetBack()
    {
        // Return to last static posiiton
        transform.position = LastPosition;

        // Activate all line obstacles, including the bottom one to stop force
        ActObj();

        // Hide explode effect, show rocket
        explosion.SetActive(false);
        rb2d.GetComponent<Renderer> ().enabled = true;
        line.GetComponent<Renderer> ().enabled = true;
        fire.GetComponent<Renderer> ().enabled = false;

    }

    private void StrikeStar()
    {
        if (player == "P1")
        {
            p1Points -= 1;
        }

        if (player == "P2")
        {
            p2Points -= 1;

        }
        Debug.Log(p1Points);
        Debug.Log(p2Points);

        // Return to original posiiton at the beginning of the level
        transform.position = LastPosition;

        // Activate all line obstacles, including the bottom one to stop force
        ActObj();

        // Hide explode effect, show rocket
        explosion.SetActive(false);
        rb2d.GetComponent<Renderer> ().enabled = true;
        line.GetComponent<Renderer> ().enabled = true;
        fire.GetComponent<Renderer> ().enabled = false;

    }

    private void StarMagnet()
    {
        if (Magnet)
        {
            foreach(GameObject point in GameObject.FindGameObjectsWithTag("Point"))
            {
                if (Vector3.Distance(transform.position, point.transform.position) < 15)
                {
                    point.transform.position = Vector3.Lerp(point.transform.position, transform.position, 0.09f);

                    //point.transform.position = Vector3.MoveTowards(transform.position, point.transform.position, 0.001f);

                    //Vector3.MoveTowards(transform.position, point.transform.position, Time.deltaTime * 1);
                    // yield return new WaitForSeconds(0.5f);
                }

            }

        }

    }

    private void Launch(float angle)
    {
        // Launch in the opposite direction of the line
        rb2d.velocity = new Vector2(launchSpeed * -1 * angle, launchSpeed * 1);

        // Freeze z to stop rotation
        rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Hide line and show engine fire
        line.GetComponent<Renderer>().enabled = false;
        fire.GetComponent<Renderer>().enabled = true;

        // Set bool to false to stop checking for launch key
        readyToLaunch = false;

        Invoke("PostLaunch", 0.5f);
    }

    private void PostLaunch()
    {
        ActObj();
    }

    // Hit the line seperating levels
    private void OnCollisionStay2D(Collision2D hit)
    {
        if (hit.gameObject.CompareTag(tag))
        {
            DeactObj();
            SetUp();
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Respawn"))
        {
            if (invincible)
            {
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), col.GetComponent<Collider2D>(), true);
                ignored.Add(col);
            } 
            else
            {
                // Show explode effect
                explosion.SetActive(true);

                // Hide everything then run Restart
                line.GetComponent<Renderer> ().enabled = false;
                rb2d.GetComponent<Renderer> ().enabled = false;
                fire.GetComponent<Renderer> ().enabled = false;

                Invoke ("Restart", 1f);
            }
        }


        //////////////////
        if (col.gameObject.CompareTag("SendBack"))
        {
            if (invincible)
            {
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), col.GetComponent<Collider2D>(), true);
                ignored.Add(col);
            }
            else
            {
                // Show explode effect
                explosion.SetActive(true);

                // Hide everything then run Restart
                line.GetComponent<Renderer> ().enabled = false;
                rb2d.GetComponent<Renderer> ().enabled = false;
                fire.GetComponent<Renderer> ().enabled = false;

                Invoke("SetBack", 1f);            
            }
        }
        //////////////////////////
        if (col.gameObject.CompareTag("StrikeStar"))
        {
            if (invincible)
            {
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), col.GetComponent<Collider2D>(), true);
                ignored.Add(col);
            }
            else
            {
                // Show explode effect
                explosion.SetActive(true);

                // Hide everything then run Restart
                line.GetComponent<Renderer> ().enabled = false;
                rb2d.GetComponent<Renderer> ().enabled = false;
                fire.GetComponent<Renderer> ().enabled = false;

                // explosion.GetComponent<Renderer> ().enabled = true;
                Invoke("StrikeStar", 1f);
            }

           
        }



        if (col.gameObject.CompareTag("Point"))
        {
            if (player == "P1")
            {
                p1Points += 1;
                points[p1Points - 1].GetComponent<Renderer>().enabled = true;
                Destroy(col.gameObject);
            }

            if (player == "P2")
            {
                p2Points += 1;
                points[p2Points - 1].GetComponent<Renderer>().enabled = true;
                Destroy(col.gameObject);
            }
            star.Play();
            Debug.Log("Play star");

            Debug.Log("P1: " + p1Points);
            Debug.Log("P2: " + p2Points);
        }

        if (col.gameObject.CompareTag("DoublePoints"))
        {
            if (player == "P1")
            {
                p1Points += 2;
                points[p1Points - 2].GetComponent<Renderer>().enabled = true;
                Destroy(col.gameObject);
            }

            if (player == "P2")
            {
                p2Points += 2;
                points[p2Points - 2].GetComponent<Renderer>().enabled = true;
                Destroy(col.gameObject);
            }

            doublestar.Play();

            Debug.Log("P1: " + p1Points);
            Debug.Log("P2: " + p2Points);
        }

        if (col.gameObject.CompareTag("first"))
        {
            LastPosition = col.transform.position;
        }
    }





        public void StopInvincible()
        {
            foreach (Collider2D s in ignored)
            {
                Physics2D.IgnoreCollision(GetComponent<Collider2D>(), s, false);
            }
        }

        // Swing pendulum 
        private void PendulumDirection()
        {
            if (transform.rotation.z > rightAngle)
            {
                swingClockwise = false;
            }
            if (transform.rotation.z < leftAngle)
            {
                swingClockwise = true;
            }
        }

        // Swing pendulum
        private void PendulumMove()
        {
            rb2d.constraints = RigidbodyConstraints2D.FreezePositionX;
            PendulumDirection();
            if (swingClockwise)
            {
                rb2d.angularVelocity = swingSpeed;
            }
            if (!swingClockwise)
            {
                rb2d.angularVelocity = -1 * swingSpeed;
            }
        }

       
    
}
   