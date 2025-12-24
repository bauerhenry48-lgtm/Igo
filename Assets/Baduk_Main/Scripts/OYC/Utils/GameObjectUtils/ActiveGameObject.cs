using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace OYC.Utils.Action
{
		public class ActiveGameObject : ActionComponent
		{
				public enum ActiveGameObjectType
				{
						None=-1,
						Start=0,
						OnEnable_Start,
						OnDisable,
						OnEnable,

				}
				public ActiveGameObjectType eventTrigger;
				public float delayTime = 0f;
				public bool flag = true;
				public List<GameObject> target;
				public ActionComponent nextAction;

				override public void DoAction ()
				{
						if (delayTime > 0f) 
								StartCoroutine (DelayAction ());
						else
								RunAction ();
				}

				IEnumerator DelayAction ()
				{
						yield return new WaitForSeconds (delayTime);
						RunAction ();
				}

				void RunAction ()
				{
						foreach (GameObject child in target) {
								child.SetActive (flag);
						}
						if (nextAction != null)
								nextAction.DoAction ();
				}

				private bool isStart = false;

				void Start ()
				{
						if (eventTrigger == ActiveGameObjectType.Start) {
								DoAction ();
						}
						isStart = true;
				}

				void OnEnable ()
				{
						if (eventTrigger == ActiveGameObjectType.OnEnable_Start || (isStart == true && eventTrigger == ActiveGameObjectType.OnEnable)) {
								DoAction ();
						}
				}

				void OnDisable ()
				{
						if (eventTrigger == ActiveGameObjectType.OnDisable) {
								DoAction ();
						}
				}
		}
}