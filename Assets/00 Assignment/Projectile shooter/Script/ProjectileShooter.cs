//references and tutorials
//https://docs.unity3d.com/6000.2/Documentation/Manual/instantiating-prefabs-projectiles.html

using UnityEngine;

public class ProjectileShooter : MonoBehaviour
{
    private void Start()
    {
        //removes projectile instance after 10 seconds
        Destroy(gameObject, 10);
    }

    private void OnCollisionEnter2D()
    {
        
        //removes the projectile when it collides with something
        Destroy(gameObject);
    }
}
