// Copyright (c) Rotorz Limited. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root.


using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace OYC.CustomAsset
{
    [CustomEditor(typeof(TextureSequence))]
    public class TextureSequenceEditor : Editor
    {

        private SerializedProperty _sprites;
        private ReorderableList list;
        private void OnEnable()
        {
            _sprites = serializedObject.FindProperty("textures");
            list = new ReorderableList(serializedObject,
               _sprites,true, true, true, true);
            list.drawElementCallback =
            (Rect rect, int index, bool isActive, bool isFocused) => {
                var element = list.serializedProperty.GetArrayElementAtIndex(index);
                rect.y += 2;
                EditorGUI.LabelField(new Rect(rect.x, rect.y, 30, EditorGUIUtility.singleLineHeight),""+index);
                EditorGUI.PropertyField(
                    new Rect(rect.x + 30, rect.y, rect.width - 30, EditorGUIUtility.singleLineHeight),
                    element, GUIContent.none);
                //// if element is struct, use like below.
                //EditorGUI.PropertyField(
                //    new Rect(rect.x + 60, rect.y, rect.width - 60 - 30, EditorGUIUtility.singleLineHeight),
                //    element.FindPropertyRelative("Prefab"), GUIContent.none);
                //EditorGUI.PropertyField(
                //    new Rect(rect.x + rect.width - 30, rect.y, 30, EditorGUIUtility.singleLineHeight),
                //    element.FindPropertyRelative("Count"), GUIContent.none);
            };
            list.drawHeaderCallback = (Rect rect) => {
                EditorGUI.LabelField(rect, "Sprite List");
            };
            list.onSelectCallback = (ReorderableList l) => {
                //// if element is struct, use like below.
                //var prefab = l.serializedProperty.GetArrayElementAtIndex(l.index).FindPropertyRelative("Prefab").objectReferenceValue as GameObject;
                var prefab = l.serializedProperty.GetArrayElementAtIndex(l.index).objectReferenceValue as Sprite;
                if (prefab)
                    EditorGUIUtility.PingObject(prefab);
            };
            //Unity로 돌아가, List에 있는 모든 요소들을 삭제해보자. 1개의 요소가 남아 있을 때 -버튼이 비활성화가 되는 것을 볼 수 있을 것이다.
            //list.onCanRemoveCallback = (ReorderableList l) => {
            //    return l.count > 1;
            //};
            //list.onRemoveCallback = (ReorderableList l) => {
            //    if (EditorUtility.DisplayDialog("Warning!",
            //        "Are you sure you want to delete the wave?", "Yes", "No"))
            //    {
            //        ReorderableList.defaultBehaviours.DoRemoveButton(l);
            //    }
            //};
            //list.onAddCallback = (ReorderableList l) => {
            //    var index = l.serializedProperty.arraySize;
            //    l.serializedProperty.arraySize++;
            //    l.index = index;
            //    var element = l.serializedProperty.GetArrayElementAtIndex(index);
            //    element.FindPropertyRelative("Type").enumValueIndex = 0;
            //    element.FindPropertyRelative("Count").intValue = 20;
            //    element.FindPropertyRelative("Prefab").objectReferenceValue =
            //            AssetDatabase.LoadAssetAtPath("Assets/Prefabs/Mobs/Cube.prefab",
            //            typeof(GameObject)) as GameObject;
            //};
            //list.onAddDropdownCallback = (Rect buttonRect, ReorderableList l) =>
            //{
            //    var menu = new GenericMenu();
            //    var guids = AssetDatabase.FindAssets("", new[] { "Assets/OYC" });
            //    foreach (var guid in guids)
            //    {
            //        var path = AssetDatabase.GUIDToAssetPath(guid);
            //        menu.AddItem(new GUIContent("Mobs/" + System.IO.Path.GetFileNameWithoutExtension(path)),
            //        false, clickHandler,
            //        new WaveCreationParams() { Type = WaveType.Mobs, Path = path });
            //    }
            //    guids = AssetDatabase.FindAssets("", new[] { "Assets/OYC" });
            //    foreach (var guid in guids)
            //    {
            //        var path = AssetDatabase.GUIDToAssetPath(guid);
            //        menu.AddItem(new GUIContent("Bosses/" + System.IO.Path.GetFileNameWithoutExtension(path)),
            //        false, clickHandler,
            //        new WaveCreationParams() { Type = WaveType.Boss, Path = path });
            //    }
            //    menu.ShowAsContext();
            //};

        }
        //public enum WaveType
        //{
        //    Mobs,
        //    Boss
        //}

        //private struct WaveCreationParams
        //{
        //    public WaveType Type;
        //    public string Path;
        //}


        //private void clickHandler(object target)
        //{
        //    var data = (WaveCreationParams)target;
        //    var index = list.serializedProperty.arraySize;
        //    list.serializedProperty.arraySize++;
        //    list.index = index;
        //    var element = list.serializedProperty.GetArrayElementAtIndex(index);
        //    element.FindPropertyRelative("Type").enumValueIndex = (int)/*Data.*/Type;
        //    element.FindPropertyRelative("Count").intValue =
        //        /*Data.*/Type == WaveType.Boss ? 1 : 20;
        //    element.FindPropertyRelative("Prefab").objectReferenceValue =
        //        AssetDatabase.LoadAssetAtPath(/*Data.*/Path, typeof(GameObject)) as GameObject;
        //    serializedObject.ApplyModifiedProperties();
        //}



        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            serializedObject.Update();
            list.DoLayoutList();
            serializedObject.ApplyModifiedProperties();
        }
        [MenuItem("Assets/CreateCustomAsset/TextureSequence")]
        public static void CreateAssetOYC_TextureSequence()
        {
            ScriptableObjectUtil.CreateAsset<TextureSequence>();
        }
    }
}