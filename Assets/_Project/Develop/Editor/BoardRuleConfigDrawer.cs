using Runtime.Configs.Gameplay.Conditions;
using Runtime.Configs.Gameplay.Rules;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomPropertyDrawer(typeof(BoardRuleConfig), true)]
    [CustomPropertyDrawer(typeof(WinConditionConfig), true)]
    [CustomPropertyDrawer(typeof(LossConditionConfig), true)]
    public class BoardRuleConfigDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUIUtility.singleLineHeight;
            if (property.isExpanded == false || property.objectReferenceValue == null)
                return height;

            return height + DrawFields(property.objectReferenceValue, Rect.zero, false);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using (new EditorGUI.PropertyScope(position, label, property))
            {
                Rect row = EditorGUI.IndentedRect(position);
                row.height = EditorGUIUtility.singleLineHeight;
                using (new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel))
                {
                    if (property.objectReferenceValue != null)
                    {
                        Rect arrow = new(row.x, row.y, 16, row.height);
                        property.isExpanded = EditorGUI.Foldout(arrow, property.isExpanded, GUIContent.none);
                    }

                    row.xMin += 16;
                    var type = fieldInfo.FieldType;
                    if (type.IsArray)
                        type = type.GetElementType();
                    else if (type.IsGenericType)
                        type = type.GetGenericArguments()[0];

                    EditorGUI.ObjectField(row, property, type, GUIContent.none);
                    if (property.isExpanded && property.objectReferenceValue != null)
                        DrawFields(property.objectReferenceValue, row, true);
                }
            }
        }

        private float DrawFields(Object asset, Rect row, bool draw)
        {
            using var rule = new SerializedObject(asset);
            SerializedProperty field = rule.GetIterator();
            float start = row.yMax;
            bool enterChildren = true;
            while (field.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (field.propertyPath == "m_Script")
                    continue;

                row.y = row.yMax + EditorGUIUtility.standardVerticalSpacing;
                row.height = EditorGUI.GetPropertyHeight(field, true);
                if (draw)
                    EditorGUI.PropertyField(row, field, true);
            }

            if (row.yMax == start)
            {
                row.y = start + EditorGUIUtility.standardVerticalSpacing;
                row.height = EditorGUIUtility.singleLineHeight;
                if (draw)
                    EditorGUI.LabelField(row, "No editable settings.", EditorStyles.miniLabel);
            }

            if (draw)
                rule.ApplyModifiedProperties();

            return row.yMax - start;
        }
    }
}
