using UnityEngine;
using System.Collections;
using System;

public class LeftClick : MonoBehaviour
{
    public Animator anim;
    private Touch touch;
    // Use this for initialization
    void Start()
    {
        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        var mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        if (mouse.x < Screen.width / 2)
            {
                if (Input.GetMouseButtonDown(0))
                {

                    anim.SetBool("LEFT", true);

                }
            else if (Input.GetMouseButtonUp(0))
            {
                anim.SetBool("LEFT", false);
            }
        }
             if (mouse.x > Screen.width / 2)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    anim.SetBool("RIGHT", true);
                }
                else if (Input.GetMouseButtonUp(0))
            {
                anim.SetBool("RIGHT", false);
            }

        }
    }
}
