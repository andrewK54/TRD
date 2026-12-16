using UnityEngine;

public class Cannon : MonoBehaviour
{
   [SerializeField] private GameObject cannonModel;
   [SerializeField] private GameObject cannonballPrefab;

   [SerializeField] private float cannonBallLifetime = 5f;
   private Transform gunPivot;
    private Transform gunCannon;
    void Start()
    {
        gunPivot = cannonModel.transform.Find("GunPivot");
        gunCannon = gunPivot.Find("Gun");

        if(gunCannon == null)
        {
            Debug.LogError("Gun cannon was not found in cannon model.");
        }
    }

    public void FireCannon(float power)
    {
        if(gunCannon == null) return;

        Transform muzzle = gunCannon.Find("Muzzle");

        if(muzzle == null)
        {
            Debug.LogError("Muzzle was not found in gun cannon.");
            return;
        }

        
        GameObject cannonball = Instantiate(
            cannonballPrefab,
            muzzle.position,
            muzzle.rotation
        );

        Destroy(cannonball, cannonBallLifetime);
        Rigidbody rb = cannonball.GetComponent<Rigidbody>();

        if(rb == null) {
            Debug.LogError("Cannonball prefab does not have a RigidBody component.");
            return;
        }

        Vector3 forceDirection = muzzle.right;

        rb.AddForce(forceDirection * power, ForceMode.Impulse);


    }
    
    void Update()
    {
        
    }
}
