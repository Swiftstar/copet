using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RestGame : MonoBehaviour {

    public Text Text_SeedNum;
    public Text Text_CoinNum;

	// Use this for initialization
	void Start () {
	    
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    public void RestGameClick()
    {
        ChangeForce.RestGame();
        FunnyGamePet.CoinNum = 0;
        Text_CoinNum.text = string.Format( "{0}/10", FunnyGamePet.CoinNum );
        FunnyGamePet.SeedNum = 10;
        Text_SeedNum.text = string.Format( "{0}/10", FunnyGamePet.SeedNum );
        gameObject.SetActive( true );
    }
}
