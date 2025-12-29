using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DojoMenuTabButtons : MonoBehaviour {
	DojoMenuTab dojoMenuTab;
	// Use this for initialization
	void Start () {
		dojoMenuTab = transform.GetComponent<DojoMenuTab> ();
	}
	
	public void PressedButtons(GameObject obj){
		switch (obj.name) {
		case "MenuBtn_easy":
			dojoMenuTab.OnCommand ("MenuBtn_easy");
			break;
		case "MenuBtn_normal":
			dojoMenuTab.OnCommand ("MenuBtn_normal");
			break;
		}
	}
}
