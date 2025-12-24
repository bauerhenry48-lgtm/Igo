
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
namespace OYC.CustomAsset
{
    [CustomEditor(typeof(AudioItem), true)]
    public class AudioItemEditor : Editor
    {
        [SerializeField]
        private AudioSource _previewer;
        public void OnEnable()
        {
            _previewer = EditorUtility.CreateGameObjectWithHideFlags("sound preview", HideFlags.HideAndDontSave, new System.Type[] { typeof(AudioSource) }).GetComponent<AudioSource>();
        }
        public void OnDisable()
        {
            DestroyImmediate(_previewer.gameObject);
        }
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            AudioItem Target = ((AudioItem)target);
            EditorGUILayout.MinMaxSlider(new GUIContent("Volume(" + Target.volume.x.ToString("0.##") + "," + Target.volume.y.ToString("0.##") + ")"), ref Target.volume.x, ref Target.volume.y, 0f, 1f);
            EditorGUILayout.MinMaxSlider(new GUIContent("Pitch("+ Target.pictch.x.ToString("0.##") +","+ Target.pictch.y.ToString("0.##") + ")"), ref Target.pictch.x, ref Target.pictch.y, -3f, 3f);
            
            EditorGUI.BeginDisabledGroup(serializedObject.isEditingMultipleObjects);
            if (GUILayout.Button("Preview"))
            {
                Target.Play(_previewer);
            }
            EditorGUI.EndDisabledGroup();
        }
        [MenuItem("Assets/CreateCustomAsset/AudioItem")]
        public static void CreateAssetOYC_AudioItem()
        {
            ScriptableObjectUtil.CreateAsset<AudioItem>();
        }
    }
}