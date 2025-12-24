using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownWindowMask : MonoBehaviour {

    public Texture txBackground_Black;
    public static Rect rcDraw = new Rect();

    // Use this for initialization
    void Start () {
        LoadResources();
    }
    void LoadResources()
    {
        txBackground_Black = Resources.Load<Texture>("PNG/COMN/COMN_BG_Black");
    }
    void OnGUI()
    {
        GUI.depth = -100;
        //MyDrawTexture(0, -544, txBackground_Black);
        MyDrawTexture(0, 540, txBackground_Black);
    }
    public static void MyDrawTexture(float x, float y, Texture texture)
    {
        if (texture == null)
            return;
        rcDraw.x = x * csGlobal.scaleH + csGlobal.left;
        rcDraw.y = y * csGlobal.scaleH + csGlobal.upper;
        rcDraw.width = texture.width * csGlobal.scaleH / 2.0f;//csc scale
        rcDraw.height = texture.height * csGlobal.scaleH / 2.0f;//csc scale
        GUI.DrawTexture(rcDraw, texture);
    }

}
