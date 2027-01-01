using System.Collections.Generic;
using Runtime.Configs.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(GridConfig))]
    public class GridConfigEditor : UnityEditor.Editor
    {
        private readonly string[] _tools = { "Required", "Forbidden", "Erase" };
        private int _tool;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty size = serializedObject.FindProperty("<GridSize>k__BackingField");
            SerializedProperty required = serializedObject.FindProperty("_requiredTiles");
            SerializedProperty forbidden = serializedObject.FindProperty("_forbiddenTiles");

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(size, new GUIContent("Grid Size"));
            if (EditorGUI.EndChangeCheck())
            {
                size.vector2IntValue = Vector2Int.Max(Vector2Int.one, size.vector2IntValue);
                Trim(required, size.vector2IntValue);
                Trim(forbidden, size.vector2IntValue);
            }

            _tool = GUILayout.Toolbar(_tool, _tools);
            EditorGUILayout.HelpBox("Mark required (+) and forbidden (X) positions here. Enable their conditions and set the forbidden limit in the minigame config.", MessageType.Info);
            DrawGrid(size.vector2IntValue, required, forbidden);
            EditorGUILayout.LabelField($"Required   {required.arraySize}      Forbidden   {forbidden.arraySize}");

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawGrid(Vector2Int size, SerializedProperty required, SerializedProperty forbidden)
        {
            if (size.x <= 0 || size.y <= 0)
                return;

            float side = Mathf.Min(23, (EditorGUIUtility.currentViewWidth - 64) / size.x);
            Rect area = GUILayoutUtility.GetRect(0, side * size.y, GUILayout.ExpandWidth(true));
            float left = area.center.x - side * size.x / 2;
            HashSet<Vector2Int> goals = ReadCells(required);
            HashSet<Vector2Int> hazards = ReadCells(forbidden);

            for (int y = 0; y < size.y; y++)
            for (int x = 0; x < size.x; x++)
            {
                Vector2Int position = new(x, y);
                Rect cell = new(left + x * side, area.y + (size.y - y - 1) * side, side - 1, side - 1);
                bool goal = goals.Contains(position);
                bool hazard = hazards.Contains(position);
                Color previous = GUI.backgroundColor;
                GUI.backgroundColor = goal ? Color.green : hazard ? Color.red : Color.gray;
                bool clicked = GUI.Button(cell, goal ? "+" : hazard ? "X" : "", EditorStyles.miniButton);
                GUI.backgroundColor = previous;
                if (clicked == false)
                    continue;

                SetCell(required, position, _tool == 0 && goal == false);
                SetCell(forbidden, position, _tool == 1 && hazard == false);
            }
        }

        private HashSet<Vector2Int> ReadCells(SerializedProperty cells)
        {
            HashSet<Vector2Int> positions = new();
            for (int i = 0; i < cells.arraySize; i++)
                positions.Add(cells.GetArrayElementAtIndex(i).vector2IntValue);
            return positions;
        }

        private void SetCell(SerializedProperty cells, Vector2Int position, bool selected)
        {
            for (int i = 0; i < cells.arraySize; i++)
            {
                if (cells.GetArrayElementAtIndex(i).vector2IntValue == position)
                {
                    cells.DeleteArrayElementAtIndex(i);
                    return;
                }
            }

            if (selected)
            {
                cells.arraySize++;
                cells.GetArrayElementAtIndex(cells.arraySize - 1).vector2IntValue = position;
            }
        }

        private void Trim(SerializedProperty cells, Vector2Int size)
        {
            RectInt bounds = new(Vector2Int.zero, size);
            for (int i = cells.arraySize - 1; i >= 0; i--)
            {
                if (bounds.Contains(cells.GetArrayElementAtIndex(i).vector2IntValue) == false)
                    cells.DeleteArrayElementAtIndex(i);
            }
        }
    }
}
