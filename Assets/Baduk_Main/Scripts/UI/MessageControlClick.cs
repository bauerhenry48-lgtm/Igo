using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public class MessageControlClick : MonoBehaviour
    {
        public int btnIndex;
        public void OnClickButton()
        {
            MessageControl.ME.OnClickButton(this);
        }
    }
}