using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace OYC.UI.Tween
{

    public class TweenScale : TweenBase
    {
        public Vector3 startValue;
        public Vector3 endValue;
        private Transform p_target;
        public Transform target
        {
            get
            {
                if (p_target == null)
                {
                    p_target = transform;
                }
                return p_target;
            }
        }
        public override void updateValue(float playProgress, float timeProgress)
        {
            if (timeProgress <= 0f || timeProgress >= 1f)
            {
                if (timeProgress <= 0f)
                {
                }
                if (timeProgress >= 1f)
                {
                }
            }
            else
            {
            }
            target.localScale = Vector3.LerpUnclamped(startValue, endValue, playProgress);
            base.updateValue(playProgress, timeProgress);
        }
    }
}