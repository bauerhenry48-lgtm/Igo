using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public interface MessageControlEvent
    {
        void OnClick_MessageControl(int callbackID, int btnIndex);
    }
}