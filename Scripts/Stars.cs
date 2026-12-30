using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stars : MonoBehaviour
{
    public GameObject selfStar;
    public GameObject oppStar;
    public GameObject oppStarEdge;

    // Start is called before the first frame update
    void Start()
    {
        selfStar.GetComponent<Renderer>().enabled = true;
        oppStar.GetComponent<Renderer>().enabled = true;
        oppStarEdge.GetComponent<Renderer>().enabled = false;
    }

    // Hide opponent's full star and show empty star to indicate the star is no longer avail
    public void OnTriggerEnter2D(Collider2D col) {
        oppStar.SetActive(false);
        oppStarEdge.GetComponent<Renderer>().enabled = true;
    }
}
