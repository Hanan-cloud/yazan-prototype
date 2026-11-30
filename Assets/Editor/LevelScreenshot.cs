using System.IO;
using UnityEditor;
using UnityEngine;

// Captures the Game view (world + Overlay UI) without touching any Canvas.
// Play mode only. The Game tab must be visible.
public class LevelScreenshot : EditorWindow
{
    private Camera levelCamera;
    private bool useLevelCamera = true;
    private int superSize = 1;

    // Temporary state (restored after the capture)
    private Camera activeCam;
    private float prevDepth;
    private bool prevEnabled;
    private RenderTexture prevTarget;

    private string pendingPath;
    private int framesLeft;
    private bool captured;
    private bool running;

    [MenuItem("Tools/Capture Full Level")]
    public static void ShowWindow()
    {
        GetWindow<LevelScreenshot>("Level Capture");
    }

    private void OnGUI()
    {
        GUILayout.Label("Full Level Screenshot", EditorStyles.boldLabel);

        EditorGUILayout.HelpBox(
            "Play mode only. Captures the Game view including the Overlay UI.\n" +
            "Image size = Game view resolution x Super Size.\n" +
            "Tip: set the Game view to a fixed resolution (e.g. 1920x1080).",
            MessageType.Info);

        useLevelCamera = EditorGUILayout.Toggle("Use Level Camera", useLevelCamera);
        using (new EditorGUI.DisabledScope(!useLevelCamera))
        {
            levelCamera = (Camera)EditorGUILayout.ObjectField("Level Camera", levelCamera, typeof(Camera), true);
        }
        superSize = EditorGUILayout.IntSlider("Super Size", superSize, 1, 4);

        using (new EditorGUI.DisabledScope(running))
        {
            if (GUILayout.Button("Save PNG"))
                Capture();
        }
    }

    private void Capture()
    {
        if (!Application.isPlaying)
        {
            Debug.LogError("Enter Play mode first.");
            return;
        }
        if (useLevelCamera && levelCamera == null)
        {
            Debug.LogError("Please assign a Camera first!");
            return;
        }

        string path = EditorUtility.SaveFilePanel("Save Level Image", "", "FullLevel.png", "png");
        if (string.IsNullOrEmpty(path)) return;

        pendingPath = path;

        // Temporarily make the level camera the top camera on screen
        if (useLevelCamera)
        {
            activeCam = levelCamera;
            prevDepth = activeCam.depth;
            prevEnabled = activeCam.enabled;
            prevTarget = activeCam.targetTexture;

            activeCam.targetTexture = null;
            activeCam.enabled = true;
            activeCam.depth = 1000f;
        }

        captured = false;
        framesLeft = 3; // let the Game view render a few frames first
        running = true;
        EditorApplication.update += Tick;
    }

    private void Tick()
    {
        if (!Application.isPlaying)
        {
            Finish();
            return;
        }

        if (framesLeft > 0)
        {
            framesLeft--;
            return;
        }

        if (!captured)
        {
            ScreenCapture.CaptureScreenshot(pendingPath, superSize);
            captured = true;
            framesLeft = 3; // the file is written at the end of the frame
            return;
        }

        Finish();
    }

    private void Finish()
    {
        EditorApplication.update -= Tick;
        running = false;

        if (activeCam != null)
        {
            activeCam.depth = prevDepth;
            activeCam.enabled = prevEnabled;
            activeCam.targetTexture = prevTarget;
        }
        activeCam = null;

        if (captured && File.Exists(pendingPath))
            Debug.Log("Saved level screenshot to: " + pendingPath);
        else if (captured)
            Debug.LogWarning("Screenshot was requested but the file was not found. Make sure the Game tab is visible.");

        Repaint();
    }

    private void OnDisable()
    {
        if (running) Finish();
    }
}