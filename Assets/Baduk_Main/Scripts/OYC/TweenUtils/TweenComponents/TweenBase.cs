using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace OYC.UI.Tween { 

    public class TweenBase : MonoBehaviour
    {
        public enum PlayMode
        {
            None,
            Once,
            Loop,
        }
        public PlayMode playMode = PlayMode.Once;
        public bool ignoreTimeScale = true;
        public float playTime = 1f;
        public AnimationCurve animationCurve;
        public UnityEngine.Events.UnityEvent event_finish;
        private float deltaTime
        {
            get
            {
                return ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
            }
        }
        protected float playDirection = 1f;
        private float p_timePrograss = 0f;
        public float timePrograss
        {
            get
            {
                return p_timePrograss;
            }
            set
            {
                p_timePrograss = value;
                updateValue(animationCurve.Evaluate(p_timePrograss), p_timePrograss);
            }
        }
        public virtual void updateValue(float playProgress, float timeProgress)
        {

        }
        public void PlayForward(bool resetPos)
        {
            playDirection = 1f;
            if (resetPos)
            {
                GotoFirst();
            }
            Play();
        }
        public void PlayReverse(bool resetPos)
        {
            playDirection = -1f;
            if (resetPos)
            {
                GotoLast();
            }
            Play();
        }
        public void Play()
        {
            this.enabled = true;
        }
        public void Pause()
        {
            this.enabled = false;
        }
        public void GotoFirst()
        {
            timePrograss = 0f;
        }
        public void GotoLast()
        {
            timePrograss = 1f;
        }

        // Update is called once per frame
        void Update()
        {
            if (playTime <= 0)
            {
                enabled = false;
                return;
            }
            timePrograss += deltaTime * playDirection / playTime;

            if ((timePrograss >= 1f && playDirection > 0f) || (timePrograss <= 0f && playDirection < 0f))
            {
                if (playMode == PlayMode.Loop)
                {
                    if (timePrograss >= 1f)
                    {
                        timePrograss = 0f;
                    }
                    else
                    {
                        timePrograss = 1f;
                    }
                }
                else
                {
                    if (timePrograss >= 1f)
                    {
                        timePrograss = 1f;
                    }
                    else
                    {
                        timePrograss = 0f;
                    }
                    event_finish.Invoke();
                    enabled = false;
                }
            }
        }
    }
}
