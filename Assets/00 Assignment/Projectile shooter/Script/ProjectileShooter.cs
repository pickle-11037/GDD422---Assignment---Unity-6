//references and tutorials
//https://docs.unity3d.com/6000.2/Documentation/Manual/instantiating-prefabs-projectiles.html

using UnityEngine;

public class ProjectileShooter : MonoBehaviour
{
    //REFERENCES AND VARIABLES ------------------------------------

    //reference to rigidbody
    private Rigidbody2D rb;

    //FUNCTIONS -----------------------------------------------------
    private void Start()
    {
        //removes projectile instance after 10 seconds
        Destroy(gameObject, 10);
    }

    private void Awake()
    {
        //sets the rigid body as the projectile's rigidbody
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 impulse)
    {
        //describes launch force, produces instant velocity change
        rb.AddForce(impulse, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D()
    {
        //removes the projectile when it collides with something
        Destroy(gameObject);
    }
}
