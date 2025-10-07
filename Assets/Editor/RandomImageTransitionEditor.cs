using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(RandomImageTransition))]
public class RandomImageTransitionEditor : Editor
{
    private RandomImageTransition targetScript;

    private void OnEnable()
    {
        targetScript = (RandomImageTransition)target;
    }

    void OnSceneGUI()
    {
        // Handle Scene View key events
        Event e = Event.current;

        if (e.type == EventType.KeyDown)
        {
            // Check for the keys defined in RandomImageTransition
            SerializedProperty detectKeyProp = serializedObject.FindProperty("detectKey");
            SerializedProperty startKeyProp = serializedObject.FindProperty("startKey");
            SerializedProperty resetKeyProp = serializedObject.FindProperty("resetKey");
            SerializedProperty correctKeyProp = serializedObject.FindProperty("correctKey");
            SerializedProperty incorrectKeyProp = serializedObject.FindProperty("incorrectKey");

            KeyCode detectKey = (KeyCode)detectKeyProp.enumValueIndex;
            KeyCode startKey = (KeyCode)startKeyProp.enumValueIndex;
            KeyCode resetKey = (KeyCode)resetKeyProp.enumValueIndex;
            KeyCode correctKey = (KeyCode)correctKeyProp.enumValueIndex;
            KeyCode incorrectKey = (KeyCode)incorrectKeyProp.enumValueIndex;

            bool keyHandled = true;

            if (e.keyCode == startKey)
            {
                // Call the TriggerRandomTransitions method using reflection or expose it as public
                targetScript.SendMessage("TriggerRandomTransitions");
            }
            else if (e.keyCode == resetKey)
            {
                // Call the ResetAllSprites method
                targetScript.SendMessage("ResetAllSprites");
            }
            else if (e.keyCode == correctKey)
            {
                // Call the CorrectPosition method
                targetScript.SendMessage("CorrectPosition");
            }
            else if (e.keyCode == incorrectKey)
            {
                // Call the IncorrectPosition method
                targetScript.SendMessage("IncorrectPosition");
            }
            else if (e.keyCode == detectKey)
            {
                // This key is handled in coroutines - we need to set a flag
                // Add a public property to your RandomImageTransition script called "DetectKeyPressed"
                targetScript.SendMessage("OnDetectKeyPressed");
            }
            else
            {
                keyHandled = false;
            }

            if (keyHandled)
            {
                // Mark the event as used so Unity doesn't process it further
                e.Use();

                // Force a repaint to ensure Unity processes our changes immediately
                SceneView.RepaintAll();
            }
        }
    }
}