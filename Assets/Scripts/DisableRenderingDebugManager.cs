using UnityEngine;

#if UNITY_EDITOR
public static class DisableRenderingDebugManager
{
    [UnityEditor.InitializeOnLoadMethod]
    private static void OnEditorLoaded()
    {
        UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
    }
}
#endif