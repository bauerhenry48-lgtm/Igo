using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace OYC.UI.Tween
{

    public class TweenPlayActionIfDeactive : TweenPlayActionBase
    {
        private void OnDisable()
        {
            DoAction();
        }
    }
}