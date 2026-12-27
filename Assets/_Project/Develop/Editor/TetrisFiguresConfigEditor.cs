#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Tiles;
using UnityEditor;
using UnityEngine;

#endregion

namespace Editor
{
    [CustomEditor(typeof(TetrisFiguresConfig))]
    public class TetrisFiguresConfigEditor : UnityEditor.Editor
    {
        private const int MaxSize = 16;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty figures = serializedObject.FindProperty(nameof(TetrisFiguresConfig.Figures));

            if (figures.arraySize == 0)
                EditorGUILayout.HelpBox("Add at least one figure before playing.", MessageType.Warning);

            for (int i = 0; i < figures.arraySize; i++)
            {
                SerializedProperty figure = figures.GetArrayElementAtIndex(i);
                SerializedProperty type = figure.FindPropertyRelative(nameof(FigureData.FigureType));
                SerializedProperty cells = figure.FindPropertyRelative(nameof(FigureData.FigureCells));

                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    string title = $"{i + 1}. {type.enumDisplayNames[type.enumValueIndex]}  ({cells.arraySize} tiles)";
                    figure.isExpanded = EditorGUILayout.Foldout(figure.isExpanded, title, true);

                    if (figure.isExpanded)
                    {
                        EditorGUILayout.PropertyField(type);
                        EditorGUILayout.PropertyField(figure.FindPropertyRelative(nameof(FigureData.Color)));
                        DrawGrid(figure.FindPropertyRelative(nameof(FigureData.GridSize)), cells);

                        if (GUILayout.Button("Remove Figure"))
                        {
                            figures.DeleteArrayElementAtIndex(i);

                            break;
                        }
                    }

                    if (cells.arraySize == 0)
                        EditorGUILayout.HelpBox("Select at least one tile before playing.", MessageType.Warning);
                }
            }

            if (GUILayout.Button("Add Figure"))
            {
                int index = figures.arraySize++;
                SerializedProperty figure = figures.GetArrayElementAtIndex(index);
                figure.FindPropertyRelative(nameof(FigureData.FigureType)).enumValueIndex = 0;
                figure.FindPropertyRelative(nameof(FigureData.Color)).intValue = (int)TileColor.Blue;
                figure.FindPropertyRelative(nameof(FigureData.GridSize)).vector2IntValue = new Vector2Int(3, 3);
                figure.FindPropertyRelative(nameof(FigureData.FigureCells)).ClearArray();
                figure.isExpanded = true;
            }

            serializedObject.ApplyModifiedProperties();
        }

        private static void DrawGrid(SerializedProperty size, SerializedProperty cells)
        {
            Dictionary<Vector2Int, int> selected = new();

            for (int i = 0; i < cells.arraySize; i++)
                selected[cells.GetArrayElementAtIndex(i).vector2IntValue] = i;

            Vector2Int dimensions = EditorGUILayout.Vector2IntField("Grid Size", size.vector2IntValue);
            dimensions.Clamp(Vector2Int.one, new Vector2Int(MaxSize, MaxSize));
            RectInt bounds = GridBounds(dimensions);

            foreach (Vector2Int tile in selected.Keys)
            {
                if (bounds.Contains(tile))
                    continue;

                bounds = GridBounds(size.vector2IntValue);
                EditorGUILayout.HelpBox("Deselect tiles outside the new grid before shrinking it.", MessageType.Info);

                break;
            }

            size.vector2IntValue = bounds.size;

            EditorGUILayout.LabelField("Click tiles to toggle. + marks the spawn origin.", EditorStyles.wordWrappedMiniLabel);
            float step = Mathf.Clamp((EditorGUIUtility.currentViewWidth - 60f) / bounds.width, 8f, 30f);
            Rect area = EditorGUILayout.GetControlRect(false, step * bounds.height);
            float left = area.center.x - step * bounds.width / 2;

            for (int y = bounds.yMax - 1; y >= bounds.yMin; y--)
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                Vector2Int tile = new(x, y);

                Rect rect = new(left + (x - bounds.xMin) * step, area.y + (bounds.yMax - 1 - y) * step,
                    step - 1, step - 1);

                bool filled = selected.TryGetValue(tile, out int index);
                GUIContent label = new(tile == Vector2Int.zero ? "+" : "", tile.ToString());
                Color background = GUI.backgroundColor;

                if (filled)
                    GUI.backgroundColor = new Color(0.25f, 0.8f, 1f);

                bool clicked = GUI.Button(rect, label);
                GUI.backgroundColor = background;

                if (!clicked)
                    continue;

                if (filled)
                {
                    cells.DeleteArrayElementAtIndex(index);
                }
                else
                {
                    int next = cells.arraySize++;
                    cells.GetArrayElementAtIndex(next).vector2IntValue = tile;
                }

                return;
            }
        }

        // Even dimensions leave the extra cell on the positive side for I and O rotations.
        private static RectInt GridBounds(Vector2Int size)
        {
            return new RectInt((Vector2Int.one - size) / 2, size);
        }
    }
}