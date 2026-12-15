using UnityEngine;
using System.Collections;

public class CannonTest : MonoBehaviour
{
    [SerializeField] private GameObject cannon;
    private Cannon cannonScript;

    private Transform gunCannon;

    private float angle = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cannonScript = cannon.GetComponent<Cannon>();
        gunCannon = cannon.transform.Find("Gun");
    }

    // Update is called once per frame
    void Update()
    { 
        if(Input.GetKeyDown(KeyCode.Space))
        {
            cannonScript.FireCannon(10f);
        }
        if(Input.GetKeyDown(KeyCode.UpArrow))
        {
            angle += 5f;
            gunCannon.localRotation = Quaternion.Euler(0,0,angle);
        }

        if(Input.GetKeyDown(KeyCode.DownArrow))
        {
            angle -= 5f;
            gunCannon.localRotation = Quaternion.Euler(0,0,angle);
        }
    }

}
