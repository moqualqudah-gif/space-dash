using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObjects : MonoBehaviour
{
    private float rotateZ;
    public float speed;
    public bool clockwiseRotation;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (clockwiseRotation == false) {
            rotateZ += Time.deltaTime * speed;
        }
        else {
            rotateZ += -Time.deltaTime * speed;
        }
        transform.rotation = Quaternion.Euler (0,0,rotateZ);
    }
}
