using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace OYC.UI.Tween
{

    public class TweenImageColor : TweenBase
    {
        public Color startValue;
        public Color endValue;
        private Image p_target;
        public Image target
        {
            get
            {
                if (p_target == null)
                {
                    p_target = GetComponent<Image>();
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
            target.color = Color.Lerp(startValue, endValue, playProgress);
            base.updateValue(playProgress, timeProgress);
        }
    }
}