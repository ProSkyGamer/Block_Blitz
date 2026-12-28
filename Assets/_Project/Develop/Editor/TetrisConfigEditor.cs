using Runtime.Configs.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(TetrisConfig), true)]
    public sealed class TetrisConfigEditor : UnityEditor.Editor
    {
        private UnityEditor.Editor _gridEditor;
        private UnityEditor.Editor _settingsEditor;
        private UnityEditor.Editor _figuresEditor;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            if (target is TetrikaConfig)
            {
                SerializedProperty shrink = serializedObject.FindProperty("_shrinkOnMatch");
                EditorGUILayout.PropertyField(shrink);
                EditorGUILayout.HelpBox(shrink.boolValue
                    ? "Matching pieces become one block at their lowest contact."
                    : "Order figures by increasing size with a unique color per tier. The first three tiers spawn. Matching the final tier removes the pair.", MessageType.Info);
            }
            DrawConfig("_gridConfig", "Grid Config", ref _gridEditor);
            DrawConfig("_settings", "Settings", ref _settingsEditor);
            DrawConfig("_figuresConfig", "Figures Config", ref _figuresEditor);
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawConfig(string field, string label, ref UnityEditor.Editor editor)
        {
            SerializedProperty property = serializedObject.FindProperty(field);
            Rect row = EditorGUILayout.GetControlRect();
            Rect foldout = new(row.x, row.y, EditorGUIUtility.labelWidth, row.height);
            property.isExpanded = EditorGUI.Foldout(foldout, property.isExpanded, label, true);
            row.xMin = foldout.xMax;
            EditorGUI.PropertyField(row, property, GUIContent.none);

            Object asset = property.objectReferenceValue;
            if (editor != null && editor.target != asset)
                DestroyImmediate(editor);

            if (!property.isExpanded || asset == null)
                return;

            CreateCachedEditor(asset, null, ref editor);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                editor.OnInspectorGUI();
        }

        private void OnDisable()
        {
            DestroyImmediate(_gridEditor);
            DestroyImmediate(_settingsEditor);
            DestroyImmediate(_figuresEditor);
        }
    }
}
