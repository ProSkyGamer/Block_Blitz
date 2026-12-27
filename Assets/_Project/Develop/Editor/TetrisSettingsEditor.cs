using Runtime.Gameplay.Features.Minigames.Tetris;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(TetrisSettings))]
    public class TetrisSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            if (!Draw(nameof(TetrisSettings.IsEndlessTime), "Endless Time").boolValue)
                Draw(nameof(TetrisSettings.MaxGameTime), "Max Game Time (s)");

            Draw(nameof(TetrisSettings.SpawnPosition), "Spawn Position");
            Draw(nameof(TetrisSettings.IsDeletingLines), "Clear Full Lines");
            Draw(nameof(TetrisSettings.IsShowingGhost), "Show Ghost");

            if (Draw(nameof(TetrisSettings.IsFallingDown), "Automatic Falling").boolValue)
                Draw(nameof(TetrisSettings.StepDelay), "Step Delay (s)");

            if (Draw(nameof(TetrisSettings.IsHasLockDelay), "Use Lock Delay").boolValue)
                Draw(nameof(TetrisSettings.LockDelay), "Lock Delay (s)");

            serializedObject.ApplyModifiedProperties();
        }

        private SerializedProperty Draw(string name, string label)
        {
            SerializedProperty property = serializedObject.FindProperty(name);
            EditorGUILayout.PropertyField(property, new GUIContent(label));
            return property;
        }
    }
}
