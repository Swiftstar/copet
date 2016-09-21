using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class Golevel : MonoBehaviour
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
        SceneManager.LoadScene("Level", LoadSceneMode.Single);
    }
}
