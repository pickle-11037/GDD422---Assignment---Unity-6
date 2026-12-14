//references and tutorials:
//https://docs.unity3d.com/6000.2/Documentation/Manual/instantiating-prefabs-projectiles.html

using UnityEngine;
using UnityEngine.InputSystem;

public class FireProjectile : MonoBehaviour
{
    //VARIABLES AND REFERENCES --------------------

    //provides access to shoot action, projecile prefab, and the pos where they will spawn
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectileSpawnPoint;

    [SerializeField] private float shootForce = 9f; //strength
    //[SerializeField] private float shootAngle = 40f; //steepness of travel

    //FUNCTIONS -------------------------------

    //LOCATE WHAT THESE ACTUALLY MEAN PLS

    private void OnEnable()
    {
        shootAction.action.Enable();
        shootAction.action.performed += OnProjectile;
    }

    private void OnDisable()
    {
        shootAction.action.performed -= OnProjectile;
        shootAction.action.Disable();
    }

    //when the shoot button is pressed, it calls the function to shoot the projectile
    private void OnProjectile(InputAction.CallbackContext context)
    {
        ShootProjectile();
    }

    private void ShootProjectile()
    {
        //calculates the direction of the throw w/ horizontal and vertical component (vertical being 0 as it shouldnt change)
        Vector2 direction = new Vector2(PlayerMovement2D.FacingDirection * shootForce, 0);

        //creates a new instance of the projectile w/o additional rotation
        GameObject instance = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);

        //getting projectileShooter script from prviously made instance
        ProjectileShooter projectile = instance.GetComponent<ProjectileShooter>();

        //launches projectile
        if (projectile != null)
        {
            projectile.Launch(direction);
        }
    }
}
