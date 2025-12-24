using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace OYC.UI.Tween
{

    public class TweenPlayActionIfActive : TweenPlayActionBase
    {
        private void OnEnable()
        {
            DoAction();
        }
    }
}