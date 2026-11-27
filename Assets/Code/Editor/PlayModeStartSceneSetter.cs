using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class PlayModeStartSceneSetter
{
    private const string StartScenePath = "Assets/Scenes/BootScene.unity";

    static PlayModeStartSceneSetter()
    {
        var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(StartScenePath);
        if (sceneAsset == null)
        {
            Debug.LogWarning($"Сцена {StartScenePath} не найдена, будет загружена текущая открытая сцена.");
            return;
        }
        EditorSceneManager.playModeStartScene = sceneAsset;
    }
}