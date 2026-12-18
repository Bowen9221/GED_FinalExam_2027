#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RG.Tweening.Editor
{
    /// <summary>
    /// Runtime window that lists every live animation and lets you inspect, pause or kill it.
    /// </summary>
    /// <remarks>
    /// Open it from <b>Window ▸ RTween ▸ Debugger</b> while in Play mode.
    /// The window talks to the engine through the public <see cref="RTween"/> diagnostics API,
    /// so it works with builds as well as with the Editor.
    /// </remarks>
    public class RTweenDebugger : EditorWindow
    {
        // ------------------------------------------------------------------ state

        readonly List<RTweenInfo> _tweens = new List<RTweenInfo>(256);
        readonly List<RTweenInfo> _filtered = new List<RTweenInfo>(256);

        Vector2 _scroll;
        string _search = string.Empty;
        bool _showPausedOnly;
        bool _autoRefresh = true;

        double _lastRefresh;

        int _activeCount;
        int _pausedCount;
        int _pooledCount;
        int _highWaterMark;
        long _totalCreated;
        long _totalCompleted;

        bool _enginePaused;

        // ------------------------------------------------------------------ menu

        [MenuItem("Window/RTween/Debugger")]
        static void Open()
        {
            var window = GetWindow<RTweenDebugger>("RTween");
            window.minSize = new Vector2(460f, 320f);
            window.Show();
        }

        // ------------------------------------------------------------------ lifecycle

        void OnEnable()
        {
            EditorApplication.update += OnEditorUpdate;
            _lastRefresh = EditorApplication.timeSinceStartup;
        }

        void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
        }

        void OnEditorUpdate()
        {
            if (!_autoRefresh) return;

            var now = EditorApplication.timeSinceStartup;
            if (now - _lastRefresh < 0.1d) return;

            Repaint();
        }

        // ------------------------------------------------------------------ data

        void RefreshData()
        {
            _tweens.Clear();

            _enginePaused = RTween.IsPaused;
            _activeCount = RTween.ActiveTweenCount;
            _pausedCount = RTween.PausedTweenCount;
            _pooledCount = RTween.PooledTweenCount;
            _highWaterMark = RTween.MaxActiveTweens;
            _totalCreated = RTween.TotalCreated;
            _totalCompleted = RTween.TotalCompleted;

            RTween.GetActiveTweens(_tweens);

            _filtered.Clear();
            for (int i = 0; i < _tweens.Count; i++)
            {
                var info = _tweens[i];
                if (_showPausedOnly && !info.IsPaused) continue;
                if (_search.Length > 0 && !MatchesSearch(info)) continue;
                _filtered.Add(info);
            }
        }

        bool MatchesSearch(RTweenInfo info)
        {
            if (info.Target != null)
            {
                string targetName = info.Target.name;
                if (targetName.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            if (info.Type.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            return info.Ease.ToString().IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ------------------------------------------------------------------ gui

        void OnGUI()
        {
            DrawToolbar();

            if (!Application.isPlaying)
            {
                EditorGUILayout.Space(6f);
                EditorGUILayout.HelpBox("RTween debugger shows live animations while the game is running.\nEnter Play mode to inspect tweens.", MessageType.Info);
                return;
            }

            RefreshData();
            DrawStatistics();

            if (_tweens.Count == 0)
            {
                EditorGUILayout.Space(4f);
                EditorGUILayout.HelpBox("No active animations.", MessageType.None);
                return;
            }

            DrawHeader();
            DrawTweenList();
        }

        void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton, GUILayout.Width(60f)))
            {
                _lastRefresh = 0d;
                Repaint();
            }

            _autoRefresh = GUILayout.Toggle(_autoRefresh, "Auto", EditorStyles.toolbarButton, GUILayout.Width(45f));
            _showPausedOnly = GUILayout.Toggle(_showPausedOnly, "Paused", EditorStyles.toolbarButton, GUILayout.Width(55f));

            GUILayout.Label("Filter", EditorStyles.miniLabel, GUILayout.Width(34f));
            _search = GUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(80f), GUILayout.ExpandWidth(true));

            GUILayout.FlexibleSpace();

            using (new EditorGUI.DisabledScope(_activeCount == 0))
            {
                if (GUILayout.Button(_enginePaused ? "Resume All" : "Pause All", EditorStyles.toolbarButton, GUILayout.Width(70f)))
                {
                    if (_enginePaused) RTween.ResumeAll();
                    else RTween.PauseAll();
                    Repaint();
                }

                if (GUILayout.Button("Kill All", EditorStyles.toolbarButton, GUILayout.Width(58f)))
                {
                    if (EditorUtility.DisplayDialog("RTween", "Kill every active animation?", "Kill All", "Cancel"))
                    {
                        RTween.KillAll();
                        Repaint();
                    }
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        void DrawStatistics()
        {
            EditorGUILayout.Space(3f);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            DrawStat("Active", _activeCount.ToString());
            DrawStat("Paused", _pausedCount.ToString());
            DrawStat("Pooled", _pooledCount.ToString());
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            DrawStat("Peak", _highWaterMark.ToString());
            DrawStat("Created", _totalCreated.ToString());
            DrawStat("Completed", _totalCompleted.ToString());
            EditorGUILayout.EndHorizontal();

            if (_enginePaused)
            {
                EditorGUILayout.LabelField("Status", "paused", EditorStyles.miniLabel);
            }
            else if (_highWaterMark > 500)
            {
                EditorGUILayout.HelpBox($"High-water mark is {_highWaterMark} tweens. Consider reusing handles or killing stale animations.", MessageType.Warning);
            }

            EditorGUILayout.EndVertical();
        }

        static void DrawStat(string label, string value)
        {
            EditorGUILayout.BeginVertical(GUILayout.MinWidth(90f));
            EditorGUILayout.LabelField(value, EditorStyles.boldLabel);
            EditorGUILayout.LabelField(label, EditorStyles.miniLabel);
            EditorGUILayout.EndVertical();
        }

        void DrawHeader()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"{_filtered.Count} of {_tweens.Count} animations", EditorStyles.miniBoldLabel);
            GUILayout.FlexibleSpace();
            if (_showPausedOnly || _search.Length > 0)
            {
                if (GUILayout.Button("Clear filters", EditorStyles.miniButton, GUILayout.Width(90f)))
                {
                    _showPausedOnly = false;
                    _search = string.Empty;
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        void DrawTweenList()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            for (int i = 0; i < _filtered.Count; i++)
                DrawTween(_filtered[i], i);

            EditorGUILayout.EndScrollView();
        }

        void DrawTween(RTweenInfo info, int index)
        {
            EditorGUILayout.BeginVertical(index % 2 == 0 ? EditorStyles.helpBox : GUI.skin.box);
            EditorGUILayout.BeginHorizontal();

            // ---- identity
            EditorGUILayout.BeginVertical(GUILayout.MinWidth(180f));
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(info.Type, EditorStyles.boldLabel);
            if (info.IsPaused)
                EditorGUILayout.LabelField("paused", EditorStyles.miniLabel, GUILayout.Width(44f));
            if (info.Delay > 0f)
                EditorGUILayout.LabelField($"delay {info.Delay:0.##}s", EditorStyles.miniLabel, GUILayout.Width(70f));
            EditorGUILayout.EndHorizontal();

            if (info.Target != null)
            {
                EditorGUILayout.ObjectField(info.Target, typeof(Object), true);
            }
            else
            {
                EditorGUILayout.LabelField("<no target>", EditorStyles.miniLabel);
            }

            EditorGUILayout.LabelField(DescribeTiming(info), EditorStyles.miniLabel);
            EditorGUILayout.EndVertical();

            GUILayout.Space(6f);

            // ---- progress + controls
            EditorGUILayout.BeginVertical();

            Rect bar = GUILayoutUtility.GetRect(10f, 18f, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint)
                EditorGUI.ProgressBar(bar, info.Progress, $"{info.Progress * 100f:0}%");

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button(info.IsPaused ? "Resume" : "Pause", EditorStyles.miniButtonLeft, GUILayout.Width(58f)))
            {
                if (info.IsPaused) RTween.Resume(info.Handle);
                else RTween.Pause(info.Handle);
                Repaint();
            }

            if (GUILayout.Button("Kill", EditorStyles.miniButtonMid, GUILayout.Width(40f)))
            {
                RTween.Kill(info.Handle);
                Repaint();
            }

            string repeatLabel = info.RepeatLabel;
            if (!string.IsNullOrEmpty(repeatLabel))
            {
                EditorGUILayout.LabelField(repeatLabel, EditorStyles.miniLabel, GUILayout.Width(48f));
            }

            if (info.IsInSequence)
            {
                EditorGUILayout.LabelField("seq", EditorStyles.miniLabel, GUILayout.Width(28f));
            }

            if (info.TimeScale != 1f)
                EditorGUILayout.LabelField($"x{info.TimeScale:0.##}", EditorStyles.miniLabel, GUILayout.Width(44f));

            if (info.UseUnscaledTime)
                EditorGUILayout.LabelField("unscaled", EditorStyles.miniLabel, GUILayout.Width(60f));

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }

        static string DescribeTiming(RTweenInfo info)
        {
            string duration = info.IsInfinite
                ? $"{info.Elapsed:0.##}s / \u221e"
                : $"{info.Elapsed:0.##}s / {info.TotalDuration:0.##}s";

            string update = info.UpdateType == UpdateType.Update ? string.Empty : $"  {info.UpdateType}";

            return $"{info.Ease}{update}  {duration}";
        }
    }
}
#endif
