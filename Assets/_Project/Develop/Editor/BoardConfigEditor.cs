using System.Linq;
using Runtime.Configs.Gameplay;
using Runtime.Configs.Gameplay.Conditions;
using Runtime.Configs.Gameplay.Rules;
using Runtime.Gameplay.Features.Minigames.Board.Results;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(BoardConfig), true)]
    public class BoardConfigEditor : UnityEditor.Editor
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
                    ? "Only the incoming piece shrinks to one block at the lowest same-color contact, then settles."
                    : "Order figures by increasing size with a unique color per tier. The first three tiers spawn. Matching the final tier removes the pair.", MessageType.Info);
            }
            DrawConfig("_gridConfig", "Grid Config", ref _gridEditor);
            DrawConfig("_settings", "Settings", ref _settingsEditor);
            DrawConfig("_figuresConfig", "Figures Config", ref _figuresEditor);
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("All active wins must be met. Any loss takes priority. A blocked spawn always ends the game.", MessageType.Info);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_winConditions"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_lossConditions"), true);
            serializedObject.ApplyModifiedProperties();
            DrawWarnings((BoardConfig)target);
        }

        private void DrawWarnings(BoardConfig config)
        {
            BoardSettingsConfig settings = config switch
            {
                TetrisConfig tetris => tetris.Settings,
                TetrikaConfig tetrika => tetrika.Settings,
                _ => null
            };

            if (settings == null || config.GridConfig == null)
                return;

            bool canCombine = config is TetrikaConfig || settings is TetrisSettingsConfig tetrisSettings &&
                tetrisSettings.BoardRules.Any(rule => rule is ShrinkOnColorMatchRuleConfig);
            ActiveBoardConditions active = new(config, settings, settings.Scoring.HasRewards(settings, canCombine));

            if (active.WinConditions.Count == 0)
                EditorGUILayout.HelpBox("No active win conditions. This game cannot be won.", MessageType.Info);

            foreach (WinConditionConfig win in config.WinConditions.Except(active.WinConditions))
            {
                if (win == null)
                    continue;

                string reason = win switch
                {
                    TimerEndedWinConditionConfig when settings.IsEndlessTime => "The timer is endless.",
                    TimerEndedWinConditionConfig => "Timer expiry already causes a loss.",
                    LinesClearedWinConditionConfig => "This mode does not clear rows.",
                    RequiredTilesWinConditionConfig => "No required cells are marked.",
                    ScoreAchievedWinConditionConfig => "No scoring actions are enabled for this mode.",
                    _ => "This condition is unavailable."
                };
                EditorGUILayout.HelpBox($"Skipping {win.name}. {reason}", MessageType.Warning);
            }

            foreach (LossConditionConfig loss in config.LossConditions.Except(active.LossConditions))
            {
                if (loss == null)
                    continue;

                string reason = loss is TimerEndedLossConditionConfig
                    ? "The timer is endless."
                    : "The number of forbidden cells does not exceed the allowed limit.";
                EditorGUILayout.HelpBox($"Skipping {loss.name}. {reason}", MessageType.Warning);
            }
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

            if (property.isExpanded == false || asset == null)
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
