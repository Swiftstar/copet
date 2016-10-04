using UnityEngine;
using System.Collections;

public class GameInit : MonoBehaviour {


    public const string LVKEY = "LV";
    public const string EXPKEY = "EXP";
    public const string FOOD1_NUM = "FOOD1NUM";
    public const string FOOD2_NUM = "FOOD2NUM";
    public const string FOOD3_NUM = "FOOD3NUM";

    public const string COINKEY = "COIN";

    public const string HUNGRYKEY = "HUNGRY";

    void Awake()
    {
        if ( !PlayerPrefs.HasKey( LVKEY ) )
            PlayerPrefs.SetInt( LVKEY, 1 );
        if ( !PlayerPrefs.HasKey( EXPKEY ) )
            PlayerPrefs.SetInt( EXPKEY, 0 );
        if ( !PlayerPrefs.HasKey( FOOD1_NUM ) )
            PlayerPrefs.SetInt( FOOD1_NUM, 0 );
        if ( !PlayerPrefs.HasKey( FOOD2_NUM ) )
            PlayerPrefs.SetInt( FOOD2_NUM, 0 );
        if ( !PlayerPrefs.HasKey( FOOD3_NUM ) )
            PlayerPrefs.SetInt( FOOD3_NUM, 0 );

        if ( !PlayerPrefs.HasKey( COINKEY ) )
            PlayerPrefs.SetInt( COINKEY, 0 );

        if ( !PlayerPrefs.HasKey( HUNGRYKEY ) )
            PlayerPrefs.SetInt( HUNGRYKEY, 100 );
    }

	// Use this for initialization
	void Start () {

	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
