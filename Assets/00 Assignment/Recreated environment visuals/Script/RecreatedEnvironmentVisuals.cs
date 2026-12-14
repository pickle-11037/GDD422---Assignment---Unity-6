//Used the following guides as references and tutorials on how to implement:
//https://blog.yarsalabs.com/parallax-effect-in-unity-2d/#implementation-of-parallax-scrolling

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RecreatedEnvironmentVisuals : MonoBehaviour
{
    //VARIABLES --------------------------------------

    //starting position of the layer
    private float StartingPosition;

    //how long the layer is in total
    private float LayerLength;

    //the amount the parallax with be
    public float ParallaxAmount;

    //camera reference
    public Camera MainCamera;


    //FUNCTIONS --------------------------------------------

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //starting x pos of layer
        StartingPosition = transform.position.x;
        //length of layer
        LayerLength = GetComponent<TilemapRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void Update()
    {

        //gets the position of the camera
        Vector3 Position = MainCamera.transform.position;
        //Calculates how much lag the layer should have
        float Temp = Position.x * (1 - ParallaxAmount);
        //Calculates the amount to shift it by
        float Distance = Position.x * ParallaxAmount;

        //setting the new position
        Vector3 NewPosition = new Vector3(StartingPosition + Distance, transform.position.y, transform.position.z);
        transform.position = NewPosition;
    }
}
