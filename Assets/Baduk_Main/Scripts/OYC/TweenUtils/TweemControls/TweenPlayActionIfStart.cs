using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace OYC.UI.Tween
{

    public class TweenPlayActionIfStart : TweenPlayActionBase
    {
        private void Start()
        {
            DoAction();
        }
    }
}