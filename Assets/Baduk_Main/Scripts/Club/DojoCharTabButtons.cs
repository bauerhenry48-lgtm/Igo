using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DojoCharTabButtons : MonoBehaviour
{
    DojoCharTab dojoCharTab;
    // Use this for initialization
    void Start()
    {
        dojoCharTab = transform.GetComponent<DojoCharTab>();
    }

    public void PressedButtons(GameObject obj)
    {
        dojoCharTab.OnCommand(obj.name);
    }
}
