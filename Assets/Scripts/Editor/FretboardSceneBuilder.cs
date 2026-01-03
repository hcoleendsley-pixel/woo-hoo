using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UIElements;
using FretAi.Visuals;
using FretAi.Core.Data;

public class FretboardSceneBuilder
{
    [MenuItem("FretAi/Build Test Scene")]
    public static void BuildScene()
    {
        // Create new scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        
        // Setup Camera
        if (Camera.main != null)
        {
            Camera.main.backgroundColor = new Color(0.1f, 0.1f, 0.1f);
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.transform.position = new Vector3(0, 0, -10);
        }

        // Create Fretboard GameObject
        var fretboardGO = new GameObject("Fretboard");
        var uiDoc = fretboardGO.AddComponent<UIDocument>();
        var visualizer = fretboardGO.AddComponent<FretboardVisualizer>();

        // Load or Create PanelSettings
        string panelSettingsPath = "Assets/UI/DefaultPanelSettings.asset";
        var panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelSettingsPath);
        if (panelSettings == null)
        {
            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            // Default settings for PanelSettings
            panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panelSettings.match = 0.5f;
            panelSettings.referenceResolution = new Vector2Int(1920, 1080);
            
            AssetDatabase.CreateAsset(panelSettings, panelSettingsPath);
            AssetDatabase.SaveAssets();
        }
        uiDoc.panelSettings = panelSettings;

        // Load and Assign UXML
        var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/UI/Layouts/Fretboard.uxml");
        if (uxml != null)
        {
            uiDoc.visualTreeAsset = uxml;
        }
        else
        {
            Debug.LogError("Could not find Fretboard.uxml at Assets/UI/Layouts/Fretboard.uxml");
        }

        // Create Tuning Asset if not exists
        string tuningPath = "Assets/StandardTuning_Gen.asset";
        var tuning = AssetDatabase.LoadAssetAtPath<Tuning>(tuningPath);
        if (tuning == null)
        {
            tuning = ScriptableObject.CreateInstance<Tuning>();
            tuning.TuningName = "Standard";
            tuning.StringMidiPitches = new int[] { 40, 45, 50, 55, 59, 64 }; // E A D G B E
            AssetDatabase.CreateAsset(tuning, tuningPath);
            AssetDatabase.SaveAssets();
        }

        // Assign Tuning to Visualizer
        var so = new SerializedObject(visualizer);
        var tuningProp = so.FindProperty("currentTuning");
        if (tuningProp != null)
        {
            tuningProp.objectReferenceValue = tuning;
        }

        // Load and Assign Scale
        string scalePath = "Assets/New Scale.asset";
        var scale = AssetDatabase.LoadAssetAtPath<FretAi.Core.Data.Scale>(scalePath);
        if (scale == null)
        {
            scale = ScriptableObject.CreateInstance<FretAi.Core.Data.Scale>();
            scale.ScaleName = "C Major";
            // Intervals: 2, 2, 1, 2, 2, 2, 1
            scale.Intervals = new int[] { 2, 2, 1, 2, 2, 2, 1 }; 
            AssetDatabase.CreateAsset(scale, scalePath);
            AssetDatabase.SaveAssets();
        }

        var scaleProp = so.FindProperty("currentScale");
        if (scaleProp != null)
        {
            scaleProp.objectReferenceValue = scale;
        }

        so.ApplyModifiedProperties();

        // Save Scene
        string scenePath = "Assets/Scenes/FretboardTest.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        Debug.Log($"Built and saved scene to {scenePath}");
        
        // Ping the object
        EditorGUIUtility.PingObject(fretboardGO);
        Selection.activeGameObject = fretboardGO;
    }
}
