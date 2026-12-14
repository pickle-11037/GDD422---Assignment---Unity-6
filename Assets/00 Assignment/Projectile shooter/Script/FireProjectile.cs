//references and tutorials:
//https://docs.unity3d.com/6000.2/Documentation/Manual/instantiating-prefabs-projectiles.html

using UnityEngine;
using UnityEngine.InputSystem;

public class FireProjectile : MonoBehaviour
{
    //VARIABLES AND REFERENCES --------------------

    //reference the shoot action
    [SerializeField] private InputActionReference shootAction;

    //assigning rigidbody objects for projectile
    public Rigidbody2D Projectile;

    //speed the projectile moves
    public float speed = 5f;


    //FUNCTIONS -------------------------------


    // Update is called once per frame
    void Update()
    {
        //checking for shoot input during frame
        if (shootAction != null)
        {
            //instantinates the prokectile and player pos
            Rigidbody2D player = Instantiate(Projectile, transform.position, transform.rotation);
            //sets the velocity of the projectile
            player.linearVelocity = transform.forward * speed;
        }
    }
}
