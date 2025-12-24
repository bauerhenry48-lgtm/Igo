using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace OYC.UI.Tween
{

    public class TweenCanvasGroup : TweenBase
    {
        [Range(0f, 1f)]
        public float startValue = 0f;
        [Range(0f, 1f)]
        public float endValue = 1f;
        private CanvasGroup p_target;
        public CanvasGroup target
        {
            get
            {
                if (p_target == null)
                {
                    p_target = GetComponent<CanvasGroup>();
                }
                return p_target;
            }
        }
        public override void updateValue(float playProgress, float timeProgress)
        {
            target.alpha = Mathf.Lerp(startValue, endValue, playProgress);
            if ((timePrograss >= 1f && playDirection > 0f) || (timePrograss <= 0f && playDirection < 0f))
            {
                if (target.alpha < 0.1f)
                {
                    target.interactable = false;
                    target.blocksRaycasts = false;
                }
                else
                {
                    target.interactable = true;
                    target.blocksRaycasts = true;
                }
            }
            else
            {
                if (target.interactable == false) target.interactable = true;
                if (target.blocksRaycasts == true) target.blocksRaycasts = false;
            }
            base.updateValue(playProgress, timeProgress);
        }
    }
}