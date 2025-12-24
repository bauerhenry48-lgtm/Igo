using UnityEngine;
using System.Collections;

public class OYC_ActiveTweenAction : MonoBehaviour {
    [Range(0f,10f)]
    [Tooltip("if this value is 0, this action is ignore... ")]
    public float deactiveThisGameObjectDelayTimeWhenStart=0f;
    [Tooltip("if this value is 0, this action is ignore... ")]
    [Range(0f, 10f)]
    public float destoryThisGameObjectDelayTimeWhenStart = 0f;
    public bool isForcePlay = false;
    [Space(30)]
    public UITweener[] tweeners;
    public enum PlayMode
    {
        None,
        PlayForword,
        PlayBack,
        SkipBegin,
        SkipEnd,
    }
    public PlayMode isPlayStart;
    public PlayMode isPlayDisable;
    public PlayMode isPlayEnable;
    // Use this for initialization
    public void Play(PlayMode mode)
    {
        switch (mode)
        {
            case PlayMode.PlayForword:
                for(int i=0;i< tweeners.Length; i++)
                {
                    if (isForcePlay == true)
                    {
                        tweeners[i].tweenFactor = 0;
                    }
                    tweeners[i].PlayForward();
                }
                break;
            case PlayMode.PlayBack:
                for (int i = 0; i < tweeners.Length; i++)
                {
                    if (isForcePlay == true)
                    {
                        tweeners[i].tweenFactor = 1;
                    }
                    tweeners[i].PlayReverse();
                }
                break;
            case PlayMode.SkipBegin:
                for (int i = 0; i < tweeners.Length; i++)
                {
                    if (isForcePlay == true)
                    {
                        tweeners[i].tweenFactor = 0 ;
                    }
                    tweeners[i].PlayForward();
                    tweeners[i].enabled = false;
                }
                break;
            case PlayMode.SkipEnd:
                for (int i = 0; i < tweeners.Length; i++)
                {
                    if (isForcePlay == true)
                    {
                        tweeners[i].tweenFactor = 1;
                    }
                    tweeners[i].PlayReverse();
                    tweeners[i].enabled = false;
                }
                break;
        }
    }
    private IEnumerator destroyThisGameObject(float delaytime)
    {
        yield return new WaitForSeconds(delaytime);
        if (this != null) GameObject.Destroy(this.gameObject);
    }
    private IEnumerator deactiveThisGameObject(float delaytime)
    {
        yield return new WaitForSeconds(delaytime);
        if (this != null) this.gameObject.SetActive(false);
    }
    void Start () {
        if (deactiveThisGameObjectDelayTimeWhenStart > 0)
        {
            StartCoroutine(deactiveThisGameObject(deactiveThisGameObjectDelayTimeWhenStart));
        }
        if (destoryThisGameObjectDelayTimeWhenStart > 0)
        {
            StartCoroutine(destroyThisGameObject(destoryThisGameObjectDelayTimeWhenStart));
        }
        Play(isPlayStart);
    }
	
    private void OnDisable()
    {
        Play(isPlayDisable);
    }

    private void OnEnable()
    {
        Play(isPlayEnable);
    }

}
