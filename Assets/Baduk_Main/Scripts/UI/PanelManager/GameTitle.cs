using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    using BOOL = System.Boolean;
    using BYTE = System.Char;
    using DWORD = System.UInt32;
    using WORD = System.UInt16;

    public class GameTitle : MonoBehaviour
    {
        [Header("Game Objects")]
        public GameObject titleObject;
        public Texture[] titleTextures;

        [Header("Properties")]
        [HideInInspector]
        public BOOL m_bEnable;
        public void Enable(BOOL bEnable)
        {
            m_bEnable = bEnable;
        }
        public void GameTitle_Constructor()
        {
            m_bEnable = Constants.TRUE;
        }
        public void Draw()
        {
            //m_plyt->GetPane("texTitle").Draw();
        }
        public void Init(string pszTexture)
        {
            int textureIndex = 0;
            if (pszTexture.Equals("GK_texTitleGame.gxt"))
                textureIndex = 0;
            else if (pszTexture.Equals("GK_texTitlePlay.gxt"))
                textureIndex = 1;
            else if (pszTexture.Equals("GK_texTitleIn.gxt"))
                textureIndex = 2;
            else if (pszTexture.Equals("GK_texTitlecheck.gxt"))
                textureIndex = 3;
            else if (pszTexture.Equals("GK_texTitleEnd.gxt"))
                textureIndex = 4;
            else if (pszTexture.Equals("GK_texTitleJiai.gxt"))
                textureIndex = 5;
            titleObject.GetComponent<UITexture>().mainTexture = titleTextures[textureIndex];
            //m_plyt->GetPicturePane("texTitle").SetTexture(m_pt2g, pszTexture);
        }
    }
}