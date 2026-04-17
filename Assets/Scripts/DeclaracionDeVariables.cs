using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int variable1 = 9;
    public float variable2 = 10.1f;
    public string variable3 = "Holaa";
    public bool variable4 = (true);

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(variable1);
        Debug.Log(variable2);
        Debug.Log(variable3);
        Debug.Log(variable4);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
