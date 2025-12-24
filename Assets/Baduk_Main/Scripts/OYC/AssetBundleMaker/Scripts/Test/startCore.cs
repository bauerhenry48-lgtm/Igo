using UnityEngine;
using System.Collections;

public class startCore : MonoBehaviour {

	// Use this for initialization
	IEnumerator Start () {
		//Debug.Log ("start");
		//Debug.Log ("call f1=1");
		yield return StartCoroutine (f1(1));
		//Debug.Log ("call f1=3");
		yield return StartCoroutine (f1(3));
		//Debug.Log ("end");
	}

	IEnumerator f1(float t){
		//Debug.Log ("f1 start: t=" + t);
		yield return new WaitForSeconds (t);
		//Debug.Log ("f1 end: t=" + t);

	}
	// Update is called once per frame
	void Update () {
	
	}
}
