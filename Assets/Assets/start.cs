using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class start : MonoBehaviour {


    // Use this for initialization
    void Start () {
        
    }
	
	// Update is called once per frame
	void Update () {
	
	}

    public void OnClick_FunnyGame()
    {
        //SceneManager.LoadScene( "level" );
        SceneManager.LoadScene( "FunnyGame" );
    }

}

