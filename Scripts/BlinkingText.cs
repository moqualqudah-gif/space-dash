using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class BlinkingText : MonoBehaviour
{
    private TMP_Text tmp;
    private bool newGame;
    public KeyCode launch;
    public KeyCode restart;

    // Use this for initialization
    void Start()
    {
        tmp = GetComponent<TMP_Text>();
        newGame = true;
    }
 
    // Update is called once per frame
    void Update()
    {
        if (newGame)
        {
            tmp.text = "press " + launch.ToString() + " to launch" +
            "\npress " + restart.ToString() + " to restart" +
            "\npress p to pause/resume";
            tmp.color = new Color(tmp.color.r,tmp.color.g,tmp.color.b, Mathf.Sin(Time.time * 5));
        }

        if (Input.GetKey(launch) || Input.GetKey(restart))
        {
            tmp.GetComponent<TMP_Text> ().enabled = false;
            newGame = false;
        }
    }
}