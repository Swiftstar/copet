using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FunnyGamePet : MonoBehaviour
{

    public Image Img_Seed;
    BoxCollider2D phy;

    Animator ani;

    public Sprite CatchSprite;



    // Use this for initialization
    void Start()
    {
        phy = GetComponent<BoxCollider2D>();
        ani = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnCollisionEnter2D( Collision2D collision )
    {
        collision.gameObject.name.Equals( "Img_Seed" );
        RestPos();
        ani.enabled = false;
        GetComponent<Image>().sprite = CatchSprite;
        Invoke( "StartMove", 1f );
    }

    void StartMove()
    {
        ani.enabled = true;
    }

    public void RestPos()
    {
        Img_Seed.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        Img_Seed.transform.localPosition = new Vector3( 0, 129.59f, 0 );
        Img_Seed.transform.localRotation = Quaternion.identity;
    }
}
