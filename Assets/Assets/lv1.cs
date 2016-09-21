using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class lv1 : MonoBehaviour
{


    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnGUI()
    {
        SceneManager.LoadScene("1", LoadSceneMode.Single);
    }
}