using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace OYC.Utils.Action
{
		public class ActiveGameObjectByObject : ActionComponent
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
				public bool isReverseflag = true;
				public ActiveGameObject gameObjectGroup;

				public List<GameObject> group {
						get {
								return gameObjectGroup.target;
						}
				}

				public GameObject flagTarget;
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
						foreach (GameObject child in group) {
								if (flagTarget != child)
										child.SetActive (isReverseflag ? !flagTarget.activeSelf : flagTarget.activeSelf);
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