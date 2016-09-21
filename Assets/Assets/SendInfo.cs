using UnityEngine;
using System.Collections;

public class SendInfo : MonoBehaviour
{

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
        bool RMB = Input.GetMouseButtonDown(0);
        if (RMB)
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

           //f(Physics.Raycast(ray,out hit)&& hit.transform.tag == "Ground")
            //{
           //   this.GetComponent<PhotonView>().RPC("RecieveMove", PhotonTargets.All, hit.point);
           //}
        }
	}
}
