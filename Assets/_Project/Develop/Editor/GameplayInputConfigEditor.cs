using System;
using Runtime.Configs.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Binding = Runtime.Configs.Gameplay.GameplayInputConfig.Binding;

namespace Editor
{
    [CustomEditor(typeof(GameplayInputConfig))]
    [CanEditMultipleObjects]
    public sealed class GameplayInputConfigEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            SerializedProperty property = serializedObject.GetIterator();
            bool enterChildren = true;
            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (property.propertyPath == "m_Script")
                    continue;

                if (!EditorGUILayout.PropertyField(property, false))
                    continue;

                using (new EditorGUI.IndentLevelScope())
                {
                    DrawKeys(property.FindPropertyRelative(nameof(Binding.Keys)));
                    SerializedProperty repeat = property.FindPropertyRelative(nameof(Binding.EnableRepeat));
                    EditorGUILayout.PropertyField(repeat);
                    if (repeat.boolValue && !repeat.hasMultipleDifferentValues)
                    {
                        EditorGUILayout.PropertyField(property.FindPropertyRelative(nameof(Binding.InitialDelay)));
                        EditorGUILayout.PropertyField(property.FindPropertyRelative(nameof(Binding.RepeatInterval)));
                    }
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private static void DrawKeys(SerializedProperty keys)
        {
            keys.isExpanded = EditorGUILayout.Foldout(keys.isExpanded, $"Keys ({keys.arraySize})", true);
            if (!keys.isExpanded)
                return;

            using (new EditorGUI.IndentLevelScope())
            {
                for (int i = 0; i < keys.arraySize; i++)
                {
                    SerializedProperty key = keys.GetArrayElementAtIndex(i);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.PropertyField(key, GUIContent.none);
                        Rect bindRect = GUILayoutUtility.GetRect(48, EditorGUIUtility.singleLineHeight, GUILayout.Width(48));
                        if (GUI.Button(bindRect, "Bind"))
                            PopupWindow.Show(bindRect, new KeyCapture(key));

                        if (GUILayout.Button("−", GUILayout.Width(24)))
                        {
                            keys.DeleteArrayElementAtIndex(i);
                            break;
                        }
                    }
                }

                if (GUILayout.Button("Add Key"))
                {
                    int index = keys.arraySize++;
                    keys.GetArrayElementAtIndex(index).intValue = (int)Key.None;
                }
            }
        }

        private sealed class KeyCapture : PopupWindowContent
        {
            private readonly UnityEngine.Object[] _targets;
            private readonly string _path;
            private string _message = "Press a key to bind";

            public KeyCapture(SerializedProperty key)
            {
                _targets = key.serializedObject.targetObjects;
                _path = key.propertyPath;
            }

            public override Vector2 GetWindowSize() => new(220, 56);

            public override void OnGUI(Rect rect)
            {
                GUILayout.Label(_message, EditorStyles.boldLabel);
                GUILayout.Label("Esc to cancel");

                Event input = Event.current;
                if (input.type != EventType.KeyDown || input.keyCode == KeyCode.None)
                    return;

                KeyCode code = input.keyCode;
                input.Use();
                if (code == KeyCode.Escape)
                {
                    editorWindow.Close();
                    return;
                }

                if (!TryConvertKey(code, out Key key))
                {
                    _message = "Unsupported key. Try another.";
                    editorWindow.Repaint();
                    return;
                }

                using (var config = new SerializedObject(_targets))
                {
                    SerializedProperty slot = config.FindProperty(_path);
                    if (slot != null)
                    {
                        slot.intValue = (int)key;
                        config.ApplyModifiedProperties();
                    }
                }

                editorWindow.Close();
            }

            // Inspector events use KeyCode. Runtime bindings use Input System Key values.
            private static bool TryConvertKey(KeyCode code, out Key key)
            {
                string name = code switch
                {
                    KeyCode.Return => nameof(Key.Enter),
                    KeyCode.LeftControl => nameof(Key.LeftCtrl),
                    KeyCode.RightControl => nameof(Key.RightCtrl),
                    KeyCode.Menu => nameof(Key.ContextMenu),
                    KeyCode.Print => nameof(Key.PrintScreen),
                    KeyCode.Break => nameof(Key.Pause),
                    _ => code.ToString().Replace("Alpha", "Digit").Replace("Keypad", "Numpad")
                };

                return Enum.TryParse(name, true, out key) && key != Key.None && char.IsLetter(name[0]);
            }
        }
    }
}
