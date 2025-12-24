using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace OYC.UI.Tween
{

    public class TweenPlayActionBase : MonoBehaviour
    {
        public TweenBase target;
        public enum PlayMode
        {
            Play,
            PlayForward,
            PlayReverse,
            Pause,
        }
        public PlayMode playMode = PlayMode.Play;
        public bool resetPlayPos = true;
        public void DoAction()
        {
            if (target == null)
            {
                TweenBase[] arr = GetComponentsInChildren<TweenBase>();
                foreach (TweenBase child in arr)
                {
                    switch (playMode)
                    {
                        case PlayMode.Play:
                            child.Play();
                            break;
                        case PlayMode.PlayForward:
                            child.PlayForward(resetPlayPos);
                            break;
                        case PlayMode.PlayReverse:
                            child.PlayReverse(resetPlayPos);
                            break;
                        case PlayMode.Pause:
                            child.Pause();
                            break;
                    }
                }
            }
            else
            {
                switch (playMode)
                {
                    case PlayMode.Play:
                        target.Play();
                        break;
                    case PlayMode.PlayForward:
                        target.PlayForward(resetPlayPos);
                        break;
                    case PlayMode.PlayReverse:
                        target.PlayReverse(resetPlayPos);
                        break;
                    case PlayMode.Pause:
                        target.Pause();
                        break;
                }
            }
        }
    }
}