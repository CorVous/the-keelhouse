using MCPForUnity.Editor.Services;
using MCPForUnity.Editor.Services.Transport.Transports;
using UnityEditor;
using UnityEngine;

internal static class NightjarBridge
{
    [InitializeOnLoadMethod]
    private static void ConnectEditor()
    {
        if (Application.isBatchMode)
            return;

        // Keep this project's transport local without changing other Unity projects.
        EditorConfigurationCache.Instance.PinStdioForSession();
        EditorApplication.delayCall += () =>
        {
            if (!StdioBridgeHost.IsRunning)
                StdioBridgeHost.StartAutoConnect();
        };
    }
}
