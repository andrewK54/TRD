using UnityEngine;

public class Cannon : MonoBehaviour
{
   [SerializeField] private GameObject cannonModel;
   [SerializeField] private GameObject cannonballPrefab;
    private Transform gunCannon;
    void Start()
    {
        gunCannon = cannonModel.transform.Find("Gun");

        if(gunCannon == null)
        {
            Debug.LogError("Gun cannon was not found in cannon model.");
        }
    }

    public void FireCannon(float power)
    {
        if(gunCannon == null) return;

        float gunPositionX = gunCannon.localPosition.x;
        float gunSize = gunCannon.localScale.x;

        float spawnPositionX = gunPositionX + (gunSize/2f);
        GameObject cannonball = Instantiate(
            cannonballPrefab,
            new Vector3(spawnPositionX, gunCannon.position.y, gunCannon.position.z),
            gunCannon.rotation
        );

        Rigidbody rb = cannonball.GetComponent<Rigidbody>();

        if(rb == null) {
            Debug.LogError("Cannonball prefab does not have a RigidBody component.");
            return;
        }

        Vector3 forceDirection = gunCannon.right;

        rb.AddForce(forceDirection * power, ForceMode.Impulse);
    }
    
    void Update()
    {
        
    }
}
