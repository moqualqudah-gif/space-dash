using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelControl : MonoBehaviour
{
    public int index;

    void OnTriggerEnter2D(Collider2D Player)
    {
        if (Player.CompareTag("P1") || Player.CompareTag("P2"))
        {
            SceneManager.LoadScene(index);
            Debug.Log("level up");
        }
    }
}
