using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace OYC.DelayRoutine
{
    public delegate void DelayCall_Func(DelayCall_Param param);
    public delegate float DelayCall_LoopFunc(DelayCall_Param param);
    public static class DelayCall
    {
        //public void test()
        //{
        //    OYC.DelayCall_Param param = (OYC.DelayCall_Param.Create
        //        .Add("p", 3)
        //        .Add("s", 10.5f)
        //        )
        //        ;
        //    StartCoroutine(OYC.DelayCall.Excute(param, 1f,
        //        delegate (OYC.DelayCall_Param p)
        //        {
        //            Debug.Log("OK", param.vF("s"));
        //        }
        //        ));
        //    StartCoroutine(OYC.DelayCall.Excute(null, 1f,
        //        delegate (OYC.DelayCall_Param p)
        //        {
        //            Debug.Log("OK", param.vF("s"));
        //        }
        //        ));
        //    StartCoroutine(OYC.DelayCall.ExcuteLoop(param,(float)param.vI("p"),
        //        delegate (OYC.DelayCall_Param fParam)
        //        {
        //            fParam.Add("p", fParam.vI("p") - 1);
        //            return (float)fParam.vI("p");
        //        }
        //        ));
        //}
        public static IEnumerator Excute(DelayCall_Param p, float delaytime, DelayCall_Func func,bool isRealtime = false)
        {
            if (isRealtime)
            {
                yield return new WaitForSeconds(delaytime);
            }else
            {
                float targetTime = Time.realtimeSinceStartup + delaytime;
                while (targetTime > Time.realtimeSinceStartup)
                    yield return null;
            }
            func(p);
        }
        public static IEnumerator ExcuteLoop(DelayCall_Param p, float startDelay, DelayCall_LoopFunc func, bool isRealtime = false)
        {
            yield return new WaitForSeconds(startDelay);
            float delay = func(p);
            while (delay > 0f)
            {
                if (isRealtime)
                {
                    yield return new WaitForSeconds(delay);
                }
                else
                {
                    float targetTime = Time.realtimeSinceStartup + delay;
                    while (targetTime > Time.realtimeSinceStartup)
                        yield return null;
                }
                delay = func(p);
            }
        }
    }
    public class DelayCall_Param
    {
        public Dictionary<string, object> saved;
        private DelayCall_Param()
        {
            saved = new Dictionary<string, object>();
        }

        static public DelayCall_Param Create
        {
            get
            {
                return new DelayCall_Param();
            }
        }
        public DelayCall_Param Add(string name, object obj)
        {
            if (saved.ContainsKey(name))
            {
                saved[name] = obj;
            }
            else
            {
                saved.Add(name, obj);
            }
            return this;
        }
        public object vO(string name)
        {
            return saved[name];
        }
        public int vI(string name)
        {
            return (int)saved[name];
        }
        public float vF(string name)
        {
            return (float)saved[name];
        }
        public byte vB(string name)
        {
            return (byte)saved[name];
        }
        public bool vb(string name)
        {
            return (bool)saved[name];
        }
        public string vS(string name)
        {
            return (string)saved[name];
        }
        public T vC<T>(string name) where T : UnityEngine.Component
        {
            return (T)saved[name];
        }
    }
}
