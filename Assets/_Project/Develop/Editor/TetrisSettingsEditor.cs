using Runtime.Gameplay.Features.Minigames.Tetris;
using Runtime.Gameplay.Features.Minigames.Tetrika;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(TetrisSettings), true)]
    public class TetrisSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            bool endless = Draw(nameof(TetrisSettings.IsEndlessTime), "Endless Time").boolValue;
            if (!endless)
                Draw(nameof(TetrisSettings.MaxGameTime), "Max Game Time (s)");

            Draw(nameof(TetrisSettings.SpawnPosition), "Spawn Position");
            bool tetrika = target is TetrikaSettings;
            if (!tetrika)
                Draw(nameof(TetrisSettings.IsDeletingLines), "Clear Full Lines");
            Draw(nameof(TetrisSettings.IsShowingGhost), "Show Ghost");

            if (!tetrika)
            {
                if (Draw(nameof(TetrisSettings.IsFallingDown), "Automatic Falling").boolValue)
                    Draw(nameof(TetrisSettings.StepDelay), "Step Delay (s)");

                if (Draw(nameof(TetrisSettings.IsHasLockDelay), "Use Lock Delay").boolValue)
                    Draw(nameof(TetrisSettings.LockDelay), "Lock Delay (s)");

                EditorGUILayout.Space();
                EditorGUILayout.PropertyField(serializedObject.FindProperty(nameof(TetrisSettings.BoardRules)), true);
            }

            EditorGUILayout.Space();
            SerializedProperty scoring = serializedObject.FindProperty(nameof(TetrisSettings.Scoring));
            scoring.isExpanded = EditorGUILayout.Foldout(scoring.isExpanded, "Scoring", true);
            if (scoring.isExpanded)
            {
                EditorGUILayout.HelpBox(tetrika ? "Each merge in a chain earns the combine reward." : "Enabled rewards add together. A combine counts when a color match shrinks a figure. The multi-row bonus applies once for two or more rows cleared together.", MessageType.Info);
                DrawReward(scoring, nameof(TetrisScoring.FigureLanding), "Figure Landing");
                if (!tetrika)
                    DrawReward(scoring, nameof(TetrisScoring.RowClear), "Row Clear (per row)");
                DrawReward(scoring, nameof(TetrisScoring.FigureCombine), "Figure Combine");
                if (!tetrika)
                    DrawReward(scoring, nameof(TetrisScoring.SoftDrop), "Soft Drop (per cell)");
                DrawReward(scoring, nameof(TetrisScoring.HardDrop), "Hard Drop (per cell)");
                if (!tetrika)
                    DrawReward(scoring, nameof(TetrisScoring.MultiRowBonus), "Multi-Row Bonus (once)");
            }

            serializedObject.ApplyModifiedProperties();
        }

        private static void DrawReward(SerializedProperty scoring, string name, string label)
        {
            SerializedProperty reward = scoring.FindPropertyRelative(name);
            SerializedProperty enabled = reward.FindPropertyRelative(nameof(TetrisScoring.Reward.Enabled));
            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(label, enabled.boolValue);
                using (new EditorGUI.DisabledScope(!enabled.boolValue))
                {
                    EditorGUILayout.PropertyField(reward.FindPropertyRelative(nameof(TetrisScoring.Reward.Points)),
                        GUIContent.none, GUILayout.Width(72));
                    GUILayout.Label("pts", GUILayout.Width(25));
                }
            }
        }

        private SerializedProperty Draw(string name, string label)
        {
            SerializedProperty property = serializedObject.FindProperty(name);
            EditorGUILayout.PropertyField(property, new GUIContent(label));
            return property;
        }
    }
}
