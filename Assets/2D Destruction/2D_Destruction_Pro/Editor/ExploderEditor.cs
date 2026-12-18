using UnityEngine;
using UnityEditor;
using ERAGANX.DestructionPro;

namespace ERAGANX.DestructionPro.EditorScripts
{
    [CustomEditor(typeof(Destructible2D), true)]
    [CanEditMultipleObjects]
    public class ExploderEditor : Editor
    {
        // Fragmentation properties
        SerializedProperty columns, rows, jitter, fragmentLayerName, fragmentTag;
        // Physics properties
        SerializedProperty fragmentColliderType, isTrigger, explosionForce, fragmentLifetime;
        // Audio properties
        SerializedProperty useSound, explosionClip, explosionVolume;
        // Auto Reset properties
        SerializedProperty autoReset, resetDelay, reassembleSpeed;
        private GUIStyle titleStyle;
        private bool showGrid = true;
        private Rect[] previewCells;
        private int previewKey;

        void OnEnable()
        {
            // Properties link කිරීම
            columns = serializedObject.FindProperty("columns");
            rows = serializedObject.FindProperty("rows");
            jitter = serializedObject.FindProperty("jitter");
            fragmentLayerName = serializedObject.FindProperty("fragmentLayerName");
            fragmentTag = serializedObject.FindProperty("fragmentTag");

            fragmentColliderType = serializedObject.FindProperty("fragmentColliderType");
            isTrigger = serializedObject.FindProperty("isTrigger");
            explosionForce = serializedObject.FindProperty("explosionForce");
            fragmentLifetime = serializedObject.FindProperty("fragmentLifetime");

            useSound = serializedObject.FindProperty("useSound");
            explosionClip = serializedObject.FindProperty("explosionClip");
            explosionVolume = serializedObject.FindProperty("explosionVolume");

            autoReset = serializedObject.FindProperty("autoReset");
            resetDelay = serializedObject.FindProperty("resetDelay");
            reassembleSpeed = serializedObject.FindProperty("reassembleSpeed");
        }

        public override void OnInspectorGUI()
        {
            Destructible2D script = (Destructible2D)target;
            serializedObject.Update(); // අගයන් Update කිරීම ආරම්භය

            EditorGUILayout.Space(10);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("materialProfile"));
            if (titleStyle == null) titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 20 };
            titleStyle.normal.textColor = new Color(0f, 0.8f, 1f);
            EditorGUILayout.LabelField("2D DESTRUCTION PRO", titleStyle);
            EditorGUILayout.LabelField("by ERAGANX (Charith Eranga)", EditorStyles.centeredGreyMiniLabel);
            EditorGUILayout.Space(10);

            // --- Fragmentation Section ---
            EditorGUILayout.BeginVertical("helpBox");
            EditorGUILayout.LabelField("Fragmentation", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("performanceProfile"));
            if (script.performanceProfile != null && GUILayout.Button(new GUIContent("Apply Performance Profile", "Applies the selected grid and pool defaults and assigns its optional shared material profile.")))
            {
                Undo.RecordObject(script, "Apply Destruction Performance Profile");
                var profilePool = script.GetComponent<FragmentPool>();
                if (profilePool != null) Undo.RecordObject(profilePool, "Apply Destruction Performance Profile");
                script.ApplyPerformanceProfile();
                EditorUtility.SetDirty(script);
                if (profilePool != null) EditorUtility.SetDirty(profilePool);
                serializedObject.Update();
            }
            EditorGUILayout.PropertyField(columns);
            EditorGUILayout.PropertyField(rows);
            EditorGUILayout.PropertyField(jitter);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("fractureSeed"));
            EditorGUILayout.PropertyField(fragmentLayerName, new GUIContent("Layer"));
            EditorGUILayout.PropertyField(fragmentTag, new GUIContent("Tag"));
            EditorGUILayout.EndVertical();

            EditorGUILayout.PropertyField(serializedObject.FindProperty("sr"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("detectionBoxSize"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("targetLayers"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("velocityThreshold"));

            EditorGUILayout.Space(5);

            // --- Physics Section ---
            EditorGUILayout.BeginVertical("helpBox");
            EditorGUILayout.LabelField("Physics", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(fragmentColliderType);
            EditorGUILayout.PropertyField(isTrigger);
            EditorGUILayout.PropertyField(explosionForce);
            EditorGUILayout.PropertyField(fragmentLifetime);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(5);

            // --- Audio Section ---
            EditorGUILayout.BeginVertical("helpBox");
            EditorGUILayout.LabelField("Audio", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(useSound);
            if (useSound.boolValue)
            {
                EditorGUILayout.PropertyField(explosionClip);
                EditorGUILayout.PropertyField(explosionVolume);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(5);

            // --- Auto Reset Section ---
            EditorGUILayout.BeginVertical("helpBox");
            EditorGUILayout.PropertyField(autoReset, new GUIContent("Auto Reset (Reassemble)"));
            if (autoReset.boolValue)
            {
                EditorGUILayout.PropertyField(resetDelay);
                EditorGUILayout.PropertyField(reassembleSpeed);
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(15);
            if (!script.TryValidate(out string setupError)) EditorGUILayout.HelpBox(setupError, MessageType.Warning);
            if (script.GetComponent<Collider2D>() == null && GUILayout.Button("Add Source Box Collider"))
            {
                var collider = Undo.AddComponent<BoxCollider2D>(script.gameObject);
                var spriteRenderer = script.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null && spriteRenderer.sprite != null)
                {
                    collider.size = spriteRenderer.sprite.bounds.size;
                    collider.offset = spriteRenderer.sprite.bounds.center;
                }
            }
            showGrid = EditorGUILayout.Toggle("Scene Grid Preview", showGrid);
            var pool = script.GetComponent<FragmentPool>();
            if (pool != null && Application.isPlaying)
            {
                EditorGUILayout.LabelField($"Fragments: {pool.ActiveCount} active / {pool.AvailableCount} pooled / {pool.PeakActiveCount} peak");
                EditorGUILayout.LabelField("Simulation", script.SimulationBackendName);
            }
            if (script.materialProfile != null && !script.materialProfile.TryValidate(out string profileError))
                EditorGUILayout.HelpBox(profileError, MessageType.Error);
            if (!Application.isPlaying && GUILayout.Button("Generate Grid Cache"))
            {
                serializedObject.ApplyModifiedProperties();
                try { script.GenerateCache(); }
                catch (System.Exception error) { Debug.LogError("2D Destruction: " + error.Message, script); }
            }

            // --- Buttons ---
            EditorGUI.BeginDisabledGroup(!Application.isPlaying || script.IsDestroyed);
            if (GUILayout.Button(new GUIContent("TEST EXPLOSION", "Starts one destruction lifecycle. Disabled until the current lifecycle has fully restored."), GUILayout.Height(30))) script.Explode();
            EditorGUI.EndDisabledGroup();
            EditorGUI.BeginDisabledGroup(!Application.isPlaying || !script.IsDestroyed || script.IsReassembling);
            if (GUILayout.Button(new GUIContent("MANUAL RESET", "Requests one restore. Repeated requests are ignored while restoration is active."), GUILayout.Height(30))) script.ManualReset();
            EditorGUI.EndDisabledGroup();

            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter Play Mode to test the explosion.", MessageType.Info);
            }

            serializedObject.ApplyModifiedProperties(); // වෙනස්කම් ස්ථිරවම Save කිරීම
        }

        private void OnSceneGUI()
        {
            if (!showGrid || Application.isPlaying) return;
            var component = (Destructible2D)target;
            var renderer = component.sr != null ? component.sr : component.GetComponent<SpriteRenderer>();
            if (renderer == null || renderer.sprite == null || component.columns < 1 || component.rows < 1 ||
                float.IsNaN(component.jitter)) return;
            int key = System.HashCode.Combine(renderer.sprite.GetInstanceID(), component.columns, component.rows, component.jitter, component.fractureSeed);
            if (previewCells == null || previewKey != key)
            {
                Bounds bounds = renderer.sprite.bounds;
                previewCells = GridFracture.Generate(new Rect(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y),
                    component.columns, component.rows, Mathf.Clamp(component.jitter, 0, 0.49f), component.fractureSeed);
                previewKey = key;
            }
            var scale = new Vector3(renderer.flipX ? -1 : 1, renderer.flipY ? -1 : 1, 1);
            using (new Handles.DrawingScope(Color.cyan, renderer.transform.localToWorldMatrix * Matrix4x4.Scale(scale)))
                foreach (Rect cell in previewCells) Handles.DrawWireCube(cell.center, cell.size);
            Handles.Label(renderer.bounds.max, $"{previewCells.Length} fragments");
        }
    }
}
