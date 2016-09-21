using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class lv4 : MonoBehaviour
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
        SceneManager.LoadScene("4", LoadSceneMode.Single);
    }

}
