#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace RG.Tweening
{
    [InitializeOnLoad]
    public static class RTweenEditorPlayModeReset
    {
        static RTweenEditorPlayModeReset()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                var go = GameObject.Find("[RTween Engine]");
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }
    }
}
#endif