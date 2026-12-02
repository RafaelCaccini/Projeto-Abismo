using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Permite navegar entre cenas clicando nos números do teclado
/// (tanto os do teclado superior quanto os do keypad numérico).
/// Pressione 1-7 no teclado ou keypad para mudar de cena.
/// </summary>
public class SceneSwitcher : MonoBehaviour
{
    // Mapeamento das cenas conforme especificado pelo usuário
    private readonly Dictionary<KeyCode, SceneInfo> sceneConfig = new Dictionary<KeyCode, SceneInfo>
    {
        { KeyCode.Alpha1, new SceneInfo("Fase 1", "Fase1") },
        { KeyCode.Keypad1, new SceneInfo("Fase 1", "Fase1") },
        { KeyCode.Alpha2, new SceneInfo("Boss Fase 1", "BossFase1") },
        { KeyCode.Keypad2, new SceneInfo("Boss Fase 1", "BossFase1") },
        { KeyCode.Alpha3, new SceneInfo("Fase 2", "Fase2") },
        { KeyCode.Keypad3, new SceneInfo("Fase 2", "Fase2") },
        { KeyCode.Alpha4, new SceneInfo("Boss Fase 2", "BossFase2") },
        { KeyCode.Keypad4, new SceneInfo("Boss Fase 2", "BossFase2") },
        { KeyCode.Alpha5, new SceneInfo("Fase 3", "Fase03") },
        { KeyCode.Keypad5, new SceneInfo("Fase 3", "Fase03") },
        { KeyCode.Alpha6, new SceneInfo("Cena Boss 3", "CenaBoss3") },
        { KeyCode.Keypad6, new SceneInfo("Cena Boss 3", "CenaBoss3") },
        { KeyCode.Alpha7, new SceneInfo("Final", "FinalCena") },
        { KeyCode.Keypad7, new SceneInfo("Final", "FinalCena") }
    };

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Debug.Log("[SceneSwitcher] Navegação de cenas ativada.");
    }

    private void Update()
    {
        foreach (var kvp in sceneConfig)
        {
            if (Input.GetKeyDown(kvp.Key))
            {
                LoadScene(kvp.Value.sceneName, kvp.Value.displayName);
            }
        }
    }

    private void LoadScene(string sceneName, string displayName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        Debug.Log($"[SceneSwitcher] Carregando cena: {displayName} ({sceneName})");

        // Limpa checkpoint
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ClearCheckpoint();
        }

        SceneManager.LoadScene(sceneName);
    }

    private struct SceneInfo
    {
        public string displayName;
        public string sceneName;

        public SceneInfo(string display, string scene)
        {
            displayName = display;
            sceneName = scene;
        }
    }
}