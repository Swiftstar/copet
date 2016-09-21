using UnityEngine;
using System.Collections;

public class TapMoveRat : MonoBehaviour
{
    bool flag = false;
    public GameObject Player;
    public Animator anim;
    public bool LEFT;
    public bool RIGHT;
    public float speed = 0.5f;
    private Vector3 target;


    void Start()
    {
        Player = gameObject;
        anim = Player.GetComponent<Animator>();
        target = transform.position;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {          
                target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                target.z = transform.position.z;

        }
        
        transform.position = Vector3.MoveTowards(transform.position, target, speed *3* Time.deltaTime);
        }


    }








