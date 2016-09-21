using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ChangeForce : MonoBehaviour {

    public enum Direction
    {
        Right,
        Left
    }

    public Slider slider;

    Direction dir = Direction.Right;

    public Rigidbody2D rigSeed;
    public ConstantForce2D seedPhy;

    float throwTime = -1f;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {

        if ( dir == Direction.Right )
            slider.value = Mathf.Min( slider.value + Time.deltaTime*slider.maxValue, slider.maxValue );
        else
            slider.value = Mathf.Max( slider.value - Time.deltaTime*slider.maxValue, slider.minValue );
        seedPhy.force = new Vector2( slider.value, 0 );

        if ( slider.value == slider.maxValue )
            dir = Direction.Left;
        else if ( slider.value == slider.minValue )
            dir = Direction.Right;

        if ( throwTime != -1f && Time.time > (throwTime+3f))
        {
            rigSeed.constraints = RigidbodyConstraints2D.FreezeAll;
            rigSeed.transform.localPosition = new Vector3( 0, 129.59f, 0 );
            rigSeed.transform.localRotation = Quaternion.identity;
        }
    }

    public void OnClick_Throw()
    {
        rigSeed.constraints = RigidbodyConstraints2D.None;
        throwTime = Time.time;
    }

}
