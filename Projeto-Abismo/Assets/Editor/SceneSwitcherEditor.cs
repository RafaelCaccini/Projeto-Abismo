using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

[CustomEditor(typeof(SceneSwitcher))]
public class SceneSwitcherEditor : Editor
{
    public override void OnInspectorGUI()
    {
        GUILayout.Label("SceneSwitcher - Navegação de Cenas", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.HelpBox(
            "1 (Alpha ou Keypad) - Fase 1\n" +
            "2 (Alpha ou Keypad) - Boss Fase 1\n" +
            "3 (Alpha ou Keypad) - Fase 2\n" +
            "4 (Alpha ou Keypad) - Boss Fase 2\n" +
            "5 (Alpha ou Keypad) - Fase 3\n" +
            "6 (Alpha ou Keypad) - Cena Boss 3\n" +
            "7 (Alpha ou Keypad) - Final",
            MessageType.Info
        );

        if (GUILayout.Button("Verificar Build Settings"))
        {
            VerifyScenesInBuild();
        }
    }

    private void VerifyScenesInBuild()
    {
        var sceneNames = new[]
        {
            "Fase1", "BossFase1", "Fase2", "BossFase2",
            "Fase03", "CenaBoss3", "FinalCena"
        };

        int found = 0;
        foreach (string sceneName in sceneNames)
        {
            bool exists = false;
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(i);
                if (path.Contains(sceneName))
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                Debug.Log($"[SceneSwitcher] ✓ {sceneName}");
                found++;
            }
            else
            {
                Debug.LogWarning($"[SceneSwitcher] ✗ {sceneName} (não encontrada nas Build Settings)");
            }
        }

        Debug.Log($"[SceneSwitcher] {found}/{sceneNames.Length} cenas encontradas");
    }
}