using UnityEngine;
using System;
using System.Collections.Generic;
namespace OYC.CustomAsset
{
    public class TextureSequence : ScriptableObject
    {
        //[HideInInspector]
        public List<Texture> textures;
        public float playtime = 0f;
        virtual public void SetTexture(UITexture target, int index)
        {
            if (textures == null || index < 0 || index >= textures.Count)
            {
                string errorMsg = "ImageSequence({0})=> Target={1},index={2}";
                errorMsg = string.Format(errorMsg, name, target.name, index);
                throw new Exception(errorMsg);
            }
            target.mainTexture = textures[index];
        }
        //virtual public void SetSprite(UI2DSprite target, int index)
        //{
        //    if (sprites == null || index < 0 || index >= sprites.Count)
        //    {
        //        string errorMsg = "ImageSequence({0})=> Target={1},index={2}";
        //        errorMsg = string.Format(errorMsg, name, target.name, index);
        //        throw new Exception(errorMsg);
        //    }
        //    target.sprite2D = sprites[index];
        //}
    }
}