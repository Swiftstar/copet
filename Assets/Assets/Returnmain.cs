using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class Returnmain : MonoBehaviour
{

    // Use this for initialization
    void Start()
    {
        float maxHeight = Screen.currentResolution.height > 728f ? Screen.currentResolution.height-100f: 728f ;
        Screen.SetResolution( (int)(maxHeight*(728f/1024f)), ( int )maxHeight, false );
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnClik_StartGame()
    {
        SceneManager.LoadScene( "main" );
    }

    //void OnGUI()
    //{
       
    //}
}
