using Runtime.Configs.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(BoardSettingsConfig), true)]
    public class BoardSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            bool endless = Draw("<IsEndlessTime>k__BackingField", "Endless Time").boolValue;
            if (endless == false)
                Draw("_maxGameTime", "Max Game Time (s)");

            Draw("<SpawnPosition>k__BackingField", "Spawn Position");
            bool tetrika = target is TetrikaSettingsConfig;
            if (tetrika == false)
                Draw("_isDeletingLines", "Clear Full Lines");
            Draw("<IsShowingGhost>k__BackingField", "Show Ghost");

            if (tetrika == false)
            {
                if (Draw("<IsFallingDown>k__BackingField", "Automatic Falling").boolValue)
                {
                    Draw("_stepDelay", "Step Delay (s)");
                    if (Draw("<IsHasLockDelay>k__BackingField", "Use Lock Delay").boolValue)
                        Draw("_lockDelay", "Lock Delay (s)");
                }

                EditorGUILayout.Space();
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_boardRules"), true);
            }

            EditorGUILayout.Space();
            Draw("_targetScore", "Target Score (0 disables)");
            SerializedProperty scoring = serializedObject.FindProperty("_scoring");
            scoring.isExpanded = EditorGUILayout.Foldout(scoring.isExpanded, "Scoring", true);
            if (scoring.isExpanded)
            {
                EditorGUILayout.HelpBox(tetrika ? "Each merge in a chain earns the combine reward." : "Enabled rewards add together. A combine counts when a color match shrinks a figure. The multi-row bonus applies once for two or more rows cleared together.", MessageType.Info);
                DrawReward(scoring, nameof(BoardScoring.FigureLanding), "Figure Landing");
                if (tetrika == false)
                    DrawReward(scoring, nameof(BoardScoring.RowClear), "Row Clear (per row)");
                DrawReward(scoring, nameof(BoardScoring.FigureCombine), "Figure Combine");
                if (tetrika == false)
                    DrawReward(scoring, nameof(BoardScoring.SoftDrop), "Soft Drop (per cell)");
                DrawReward(scoring, nameof(BoardScoring.HardDrop), "Hard Drop (per cell)");
                if (tetrika == false)
                    DrawReward(scoring, nameof(BoardScoring.MultiRowBonus), "Multi-Row Bonus (once)");
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawReward(SerializedProperty scoring, string name, string label)
        {
            SerializedProperty reward = scoring.FindPropertyRelative($"<{name}>k__BackingField");
            SerializedProperty enabled = reward.FindPropertyRelative("<Enabled>k__BackingField");
            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(label, enabled.boolValue);
                using (new EditorGUI.DisabledScope(enabled.boolValue == false))
                {
                    EditorGUILayout.PropertyField(reward.FindPropertyRelative("<Points>k__BackingField"),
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
