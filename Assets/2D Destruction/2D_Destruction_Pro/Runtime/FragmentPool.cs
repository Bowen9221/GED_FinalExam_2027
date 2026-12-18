using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ERAGANX.DestructionPro
{
    /// <summary>Scene-owned bounded pool. A checkout reserves an entry until ReturnFragment is called.</summary>
    public class FragmentPool : MonoBehaviour
    {
        // Retained for source compatibility. Destructibles use their explicitly associated pool.
        public static FragmentPool Instance;
        [Min(0), Tooltip("Number of fragment GameObjects to create during initialization. Prewarming shifts creation work out of gameplay.")] public int poolSize = 100;
        [Min(1), Tooltip("Hard cap on total pooled fragment objects, including active leases.")] public int maximumSize = 4096;
        [Tooltip("Allows the pool to create objects on demand up to Maximum Size when capacity is unavailable.")] public bool autoExpand = true;
        private readonly Stack<GameObject> available = new Stack<GameObject>();
        private readonly Dictionary<GameObject, Entry> entries = new Dictionary<GameObject, Entry>();
        private readonly HashSet<GameObject> leased = new HashSet<GameObject>();
        private Transform fragmentRoot;

        private sealed class Entry
        {
            public Rigidbody2D Body;
            public MeshFilter Filter;
            public MeshRenderer Renderer;
            public BoxCollider2D Box;
            public PolygonCollider2D Polygon;
        }

        public int ActiveCount => leased.Count;
        public int AvailableCount => available.Count;
        public int TotalCount => entries.Count;
        public int PeakActiveCount { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            poolSize = Mathf.Clamp(poolSize, 0, maximumSize);
            Prewarm(poolSize);
        }

        /// <summary>Creates inactive entries during loading. Count is total capacity, not an additional allocation.</summary>
        public void Prewarm(int count)
        {
            if (count < 0 || count > maximumSize)
                throw new ArgumentOutOfRangeException(nameof(count), "Prewarm count exceeds Maximum Size.");
            while (entries.Count < count) CreateNewFragment();
        }

        /// <summary>Reserves enough capacity before destruction changes the original object.</summary>
        public bool EnsureAvailable(int count)
        {
            if (count < 0) return false;
            if (available.Count >= count) return true;
            int required = leased.Count + count;
            if (!autoExpand || required > maximumSize) return false;
            Prewarm(required);
            return true;
        }

        private void CreateNewFragment()
        {
            if (fragmentRoot == null)
            {
                var root = new GameObject("ERAGANX_FragmentPool");
                SceneManager.MoveGameObjectToScene(root, gameObject.scene);
                fragmentRoot = root.transform;
            }
            var obj = new GameObject("ERAGANX_Fragment");
            obj.SetActive(false);
            obj.transform.SetParent(fragmentRoot);
            var entry = new Entry
            {
                Filter = obj.AddComponent<MeshFilter>(),
                Renderer = obj.AddComponent<MeshRenderer>(),
                Box = obj.AddComponent<BoxCollider2D>(),
                Polygon = obj.AddComponent<PolygonCollider2D>(),
                Body = obj.AddComponent<Rigidbody2D>()
            };
            entry.Box.enabled = entry.Polygon.enabled = false;
            entry.Body.simulated = false;
            entries.Add(obj, entry);
            available.Push(obj);
        }

        /// <summary>Returns an inactive, exclusively reserved fragment. Configure it before activation.</summary>
        public GameObject GetFragment()
        {
            if (!EnsureAvailable(1)) throw new InvalidOperationException("Fragment pool exhausted. Prewarm more entries or increase Maximum Size.");
            var obj = available.Pop();
            if (obj == null) throw new InvalidOperationException("A pooled fragment was destroyed externally. Return fragments to the pool instead of destroying them.");
            leased.Add(obj);
            PeakActiveCount = Mathf.Max(PeakActiveCount, leased.Count);
            return obj;
        }

        /// <summary>Returns an owned checkout once. Foreign or duplicate returns do not alter the pool.</summary>
        public bool ReturnFragment(GameObject fragment)
        {
            if (fragment == null || !leased.Remove(fragment)) return false;
            Entry entry = entries[fragment];
            fragment.SetActive(false);
            // Remove fixtures before changing Rigidbody2D state. Polygon fixture rebuilds
            // must never observe the previous owner's geometry or a partial path update.
            entry.Body.simulated = false;
            entry.Box.enabled = false;
            entry.Polygon.enabled = false;
            entry.Body.linearVelocity = Vector2.zero;
            entry.Body.angularVelocity = 0f;
            entry.Body.bodyType = RigidbodyType2D.Dynamic;
            entry.Body.mass = 1f;
            entry.Body.gravityScale = 1f;
            entry.Body.linearDamping = 0f;
            entry.Body.angularDamping = 0.05f;
            entry.Body.constraints = RigidbodyConstraints2D.None;
            entry.Box.sharedMaterial = entry.Polygon.sharedMaterial = null;
            entry.Box.isTrigger = entry.Polygon.isTrigger = false;
            entry.Filter.sharedMesh = null;
            entry.Renderer.sharedMaterial = null;
            entry.Renderer.SetPropertyBlock(null);
            entry.Renderer.enabled = true;
            fragment.transform.SetParent(fragmentRoot, false);
            fragment.transform.localPosition = Vector3.zero;
            fragment.transform.localRotation = Quaternion.identity;
            fragment.transform.localScale = Vector3.one;
            fragment.layer = 0;
            fragment.tag = "Untagged";
            available.Push(fragment);
            return true;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (fragmentRoot == null) return;
            if (Application.isPlaying) Destroy(fragmentRoot.gameObject);
            else DestroyImmediate(fragmentRoot.gameObject);
        }
    }
}
