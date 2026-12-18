using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace ERAGANX.DestructionPro
{
    public enum ColliderType { Box, Polygon, None }

    [AddComponentMenu("ERAGANX/Destruction Pro/Destructible 2D")]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(FragmentPool))]
    [DisallowMultipleComponent]
    public class Destructible2D : MonoBehaviour
    {
        [Header("Shared Material Response (Optional)")]
        [Tooltip("Optional shared physics, lifetime, audio and fragment material response. Use a profile to reuse the same response across objects.")] public DestructionMaterialProfile materialProfile;
        [Tooltip("Optional profile for applying Lite grid, pool and physics defaults. It does not guarantee platform performance.")] public DestructionPerformanceProfile performanceProfile;
        public event System.Action<Destructible2D> Destroyed;
        public event System.Action<Destructible2D> Restored;
        /// <summary>Raised after the source is replaced by its generated fragments.</summary>
        public event System.Action<Destructible2D> OnDestroyed;
        /// <summary>Raised after the original source visual and physics state are restored.</summary>
        public event System.Action<Destructible2D> OnRestored;
        /// <summary>Raised when the existing restore workflow starts.</summary>
        public event System.Action<Destructible2D> OnReassembleRequested;
        public bool IsDestroyed => hasExploded;
        public bool IsReassembling => reassembling;
        [Header("Fragmentation Settings")]
        [Tooltip("Number of grid columns. The product of columns and rows sets the generated fragment count.")] public int columns = 4;
        [Tooltip("Number of grid rows. The product of columns and rows sets the generated fragment count.")] public int rows = 4;
        [Tooltip("Seed used to reproduce randomized grid boundaries.")] public int fractureSeed;
        [Range(0, 0.5f)] [Tooltip("Maximum randomized grid-boundary offset as a fraction of cell size. Set to zero for regular cells.")] public float jitter = 0.2f;
        [Tooltip("Layer assigned to generated fragments. If the named layer is unavailable, the source layer is used.")] public string fragmentLayerName = "Fragments";
        [Tooltip("Tag assigned to generated fragments. The tag must exist in the project.")] public string fragmentTag = "Untagged";

        [Header("Fragment Physics")]
        [Tooltip("Collider shape used for generated grid fragments. Polygon follows the fragment outline; Box uses simpler bounds.")] public ColliderType fragmentColliderType = ColliderType.Polygon;
        [Tooltip("Makes generated fragment colliders triggers instead of solid colliders.")] public bool isTrigger = false;
        [Tooltip("Outward force applied to generated fragments when destruction begins.")] public float explosionForce = 12f;
        [Tooltip("Time before fragments are returned to the pool when automatic reassembly is disabled.")] public float fragmentLifetime = 2.0f;

        [Header("Predictive Detection")]
        [Tooltip("World-space size of the overlap box used to detect approaching objects.")] public Vector2 detectionBoxSize = new Vector2(4.5f, 4.5f);
        [Tooltip("Only colliders on these layers are considered by predictive detection and automatic trigger destruction.")] public LayerMask targetLayers;
        [Tooltip("Intruder speed above which the source collider temporarily becomes a trigger for predictive detection.")] public float velocityThreshold = 10f;

        [Header("Auto Reset (Reassemble)")]
        [Tooltip("Keeps fragments active and automatically restores the source after the configured delay.")] public bool autoReset = false;
        [Tooltip("Delay before the automatic restore sequence begins.")] public float resetDelay = 3.0f;
        [Tooltip("Interpolation speed used by the animated restore sequence.")] public float reassembleSpeed = 2.0f;

        [Header("Audio Settings")]
        [Tooltip("Plays the local explosion clip when the object breaks, unless a material profile supplies its own clip.")] public bool useSound = false;
        [Tooltip("Optional sound used when Use Sound is enabled and no profile break sound is assigned.")] public AudioClip explosionClip;
        [Range(0f, 1f)] [Tooltip("Playback volume for the local explosion clip.")] public float explosionVolume = 1.0f;

        [Tooltip("SpriteRenderer used as the source visual. Assigned automatically when left empty.")] public SpriteRenderer sr;
        private bool hasExploded = false;
        private Collider2D mainCollider;
        private bool wasInside = false;
        private bool triggerBeforePrediction, predictiveOverride;
        private FragmentPool fragmentPool;
        private Mesh[] cachedMeshes;
        private FragmentData[] cachedFragments;
        private Vector2[][][] cachedColliderPaths;
        private Sprite cachedSprite;
        private Material cachedSourceMaterial;
        private int cachedColumns, cachedRows, cachedSeed;
        private float cachedJitter;
        private Material fragmentMaterial;
        private bool rendererWasEnabled, colliderWasEnabled, colliderWasTrigger;
        private ImpactData? pendingImpact;
        private bool reassembling;
        private bool reassembleEventSent;
        private Coroutine resetSequence;
        private int resetSequenceGeneration;
        private MaterialPropertyBlock fadeProperties;
        private int colorProperty;
        private Rigidbody2D sourceBody;
        private bool sourceWasSimulated;
        private FragmentMotion[] simulationStates;
        private FragmentPhysicsMode selectedPhysicsMode;
        private FragmentData[] pendingGeometry;
        public int ActiveFragmentCount => activeFragments.Count;
        public string SimulationBackendName => selectedPhysicsMode == FragmentPhysicsMode.Lightweight ? "Managed C#" : "Rigidbody2D";
        private List<FragmentInstance> activeFragments = new List<FragmentInstance>();

        struct FragmentInstance
        {
            public GameObject go;
            public FragmentData data;
            public Mesh mesh;
            public bool ownsMesh;
            public Vector3 targetPos;
            public Rigidbody2D rb;
            public Quaternion targetRotation;
            public Vector3 originalScale;
            public MeshRenderer renderer;
            public float age, lifetime, fadeDuration, scaleDuration, gravity, drag, angularDrag;
            public bool lightweight;
            public FragmentMotion motion;
        }

        protected virtual void Start()
        {
            Initialize();
        }

        void Initialize()
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            if (mainCollider == null) mainCollider = GetComponent<Collider2D>();
            if (fragmentPool == null) fragmentPool = GetComponent<FragmentPool>();
            if (sourceBody == null) sourceBody = GetComponent<Rigidbody2D>();
            if (fadeProperties == null) fadeProperties = new MaterialPropertyBlock();
            colorProperty = Shader.PropertyToID("_Color");
        }

        protected virtual void FixedUpdate()
        {
            if (hasExploded || mainCollider == null) return;
            Vector2 scaledBox = new Vector2(transform.localScale.x * detectionBoxSize.x, transform.localScale.y * detectionBoxSize.y);
            Collider2D intruder = Physics2D.OverlapBox(transform.position, scaledBox, transform.eulerAngles.z, targetLayers);

            if (intruder != null)
            {
                if (!wasInside)
                {
                    Rigidbody2D rb = intruder.attachedRigidbody;
                    if (rb != null)
                    {
                        triggerBeforePrediction = mainCollider.isTrigger;
                        predictiveOverride = true;
                        mainCollider.isTrigger = rb.linearVelocity.magnitude > velocityThreshold;
                    }
                    wasInside = true;
                }
            }
            else if (wasInside)
            {
                wasInside = false;
                if (predictiveOverride) mainCollider.isTrigger = triggerBeforePrediction;
                predictiveOverride = false;
            }
        }

        protected virtual void Update()
        {
            if (!hasExploded || reassembling) return;
            if (selectedPhysicsMode == FragmentPhysicsMode.Lightweight && activeFragments.Count > 0)
            {
                for (int i = 0; i < activeFragments.Count; i++) simulationStates[i] = activeFragments[i].motion;
                var settings = activeFragments[0];
                for (int i = 0; i < activeFragments.Count; i++)
                    FragmentSimulation.Step(ref simulationStates[i], Physics2D.gravity * settings.gravity,
                        settings.drag, settings.angularDrag, Time.deltaTime);
            }
            for (int i = activeFragments.Count - 1; i >= 0; i--)
            {
                FragmentInstance fragment = activeFragments[i];
                if (fragment.go == null) { activeFragments.RemoveAt(i); continue; }
                fragment.age = fragment.lightweight ? simulationStates[i].Age : fragment.age + Time.deltaTime;
                if (!autoReset && fragment.age >= fragment.lifetime)
                {
                    activeFragments.RemoveAt(i);
                    ReturnFragment(fragment);
                    continue;
                }
                if (fragment.lightweight)
                {
                    fragment.motion = simulationStates[i];
                    Vector3 position = fragment.go.transform.position;
                    position.x = fragment.motion.Position.x; position.y = fragment.motion.Position.y;
                    fragment.go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, fragment.motion.Rotation));
                }
                if (!autoReset)
                {
                    fragment.go.transform.localScale = fragment.originalScale * FragmentSimulation.RemainingFraction(
                        fragment.age, fragment.lifetime, fragment.scaleDuration);
                    Color color = sr.color;
                    color.a *= FragmentSimulation.RemainingFraction(fragment.age, fragment.lifetime, fragment.fadeDuration);
                    fadeProperties.SetColor(colorProperty, color);
                    fragment.renderer.SetPropertyBlock(fadeProperties);
                }
                activeFragments[i] = fragment;
            }
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (!hasExploded && ((1 << other.gameObject.layer) & targetLayers) != 0) Explode();
        }

        public void Explode()
        {
            if (hasExploded) return;
            Initialize();
            if (!TryValidate(out string setupError))
            {
                Debug.LogError("2D Destruction: " + setupError, this);
                return;
            }
            if (materialProfile != null && !materialProfile.TryValidate(out string profileError))
            {
                Debug.LogError("2D Destruction: " + profileError, this);
                return;
            }
            if (!isActiveAndEnabled) return;
            if (sr.sprite.packed && sr.sprite.packingMode == SpritePackingMode.Tight)
            {
                Debug.LogError("2D Destruction: grid fragments require a Full Rect sprite atlas; disable Tight Packing.", this);
                return;
            }
            try { GenerateCache(); }
            catch (System.ArgumentException error) { Debug.LogError("2D Destruction: " + error.Message, this); return; }
            catch (System.InvalidOperationException error) { Debug.LogError("2D Destruction: " + error.Message, this); return; }
            if (!fragmentPool.EnsureAvailable(cachedFragments.Length))
            {
                Debug.LogError("2D Destruction: insufficient pool capacity. Increase prewarm/maximum size or enable expansion.", this);
                return;
            }
            rendererWasEnabled = sr.enabled;
            colliderWasEnabled = mainCollider != null && mainCollider.enabled;
            colliderWasTrigger = mainCollider != null && (predictiveOverride ? triggerBeforePrediction : mainCollider.isTrigger);
            sourceWasSimulated = sourceBody != null && sourceBody.simulated;
            var requestedMode = materialProfile != null ? materialProfile.physicsMode : FragmentPhysicsMode.Rigidbody2D;
            if (requestedMode != selectedPhysicsMode)
            {
                selectedPhysicsMode = requestedMode;
            }
            if (requestedMode != FragmentPhysicsMode.Rigidbody2D)
            {
                if (simulationStates == null || simulationStates.Length < cachedFragments.Length)
                    simulationStates = new FragmentMotion[cachedFragments.Length];
            }
            if (sourceBody != null) sourceBody.simulated = false;
            hasExploded = true;

            AudioClip clip = materialProfile != null ? materialProfile.breakSound : explosionClip;
            if ((materialProfile != null || useSound) && clip != null)
                AudioSource.PlayClipAtPoint(clip, transform.position, materialProfile != null ? materialProfile.volume : explosionVolume);

            GenerateFragments();
            sr.enabled = false;
            if (mainCollider != null) mainCollider.enabled = false;

            // Auto reset retains fragments; ordinary lifetimes are advanced in the controller update.
            if (autoReset) StartResetSequence(resetDelay);
            RaiseDestroyed();
        }

        /// <summary>Applies a validated generic impact; radius zero means an explicitly targeted hit.</summary>
        public void ApplyImpact(ImpactData impact)
        {
            if (!impact.IsValid) throw new System.ArgumentException("Impact values must be finite and force/radius nonnegative.", nameof(impact));
            if (!isActiveAndEnabled || hasExploded) return;
            Initialize();
            if (materialProfile != null && impact.Force < materialProfile.minimumImpactForce) return;
            if (impact.Radius > 0f && sr != null &&
                ((Vector2)sr.bounds.ClosestPoint(impact.Position) - impact.Position).sqrMagnitude > impact.Radius * impact.Radius) return;
            pendingImpact = impact;
            try { Explode(); }
            finally { pendingImpact = null; }
        }

        /// <summary>Starts the existing animated restore workflow.</summary>
        public void Reassemble() => ManualReset();

        /// <summary>Applies the assigned performance preset to this object and its pool, if one is assigned.</summary>
        public bool ApplyPerformanceProfile() => performanceProfile != null && performanceProfile.ApplyTo(this);

        /// <summary>Raises the source-object lifecycle notification. Legacy subclasses may forward it.</summary>
        protected virtual void RaiseDestroyed()
        {
            NotifyLifecycle(Destroyed);
            NotifyLifecycle(OnDestroyed);
        }
        /// <summary>Raises the restored lifecycle notification. Legacy subclasses may forward it.</summary>
        protected virtual void RaiseRestored()
        {
            NotifyLifecycle(Restored);
            NotifyLifecycle(OnRestored);
        }

        protected virtual void RaiseReassembleRequested() => NotifyLifecycle(OnReassembleRequested);

        private void NotifyLifecycle(System.Action<Destructible2D> handlers)
        {
            if (handlers == null) return;
            foreach (System.Action<Destructible2D> handler in handlers.GetInvocationList())
                try { handler(this); } catch (System.Exception exception) { Debug.LogException(exception, this); }
        }

        /// <summary>Checks configuration without modifying shared profiles or generating fragments.</summary>
        public bool TryValidate(out string error)
        {
            var sourceRenderer = sr != null ? sr : GetComponent<SpriteRenderer>();
            var sourcePool = GetComponent<FragmentPool>();
            if (string.IsNullOrEmpty(fragmentTag)) { error = "Select a valid fragment tag (Untagged is the default)."; return false; }
            try { gameObject.CompareTag(fragmentTag); }
            catch (UnityException) { error = "Create the configured fragment tag or use Untagged."; return false; }
            if (sourceRenderer == null || sourceRenderer.sprite == null || sourceRenderer.sharedMaterial == null)
                error = "Assign a SpriteRenderer with a sprite and material.";
            else if (columns < 1 || rows < 1)
                error = "Grid rows and columns must be positive.";
            else if (!ImpactData.Finite(jitter) || !ImpactData.Finite(explosionForce) || explosionForce < 0f ||
                !ImpactData.Finite(fragmentLifetime) || fragmentLifetime < 0f || !ImpactData.Finite(resetDelay) || resetDelay < 0f ||
                !ImpactData.Finite(reassembleSpeed) || reassembleSpeed <= 0f)
                error = "Use finite nonnegative force/lifetime/reset delay and a positive reassemble speed.";
            else if (sourcePool == null || (long)columns * rows > sourcePool.maximumSize)
                error = "Add a FragmentPool with sufficient Maximum Size for this grid.";
            else if (!ImpactData.Finite(sourceRenderer.transform.lossyScale.x) || !ImpactData.Finite(sourceRenderer.transform.lossyScale.y) ||
                Mathf.Abs(sourceRenderer.transform.lossyScale.x) < 1e-6f || Mathf.Abs(sourceRenderer.transform.lossyScale.y) < 1e-6f)
                error = "Sprite scale must be finite and nonzero.";
            else if (sourceRenderer.drawMode != SpriteDrawMode.Simple)
                error = "Use Simple SpriteRenderer draw mode; sliced/tiled sprites are not supported by grid generation.";
            else if (materialProfile != null && !materialProfile.TryValidate(out error)) return false;
            else { error = null; return true; }
            return false;
        }

        // exploder.ManualReset();
        public void ManualReset()
        {
            // Repeated requests during restoration must not restart or overlap the animation.
            if (!hasExploded || reassembling || reassembleEventSent) return;
            CancelResetSequence(); // Cancels the delayed Auto Reset sequence, if one is pending.
            int generation = resetSequenceGeneration;

            // Set this before notifying user callbacks so a re-entrant ManualReset is harmless.
            reassembleEventSent = true;
            RaiseReassembleRequested();
            if (generation != resetSequenceGeneration || !hasExploded || !isActiveAndEnabled) return;

            reassembling = true;
            resetSequence = StartCoroutine(ResetSequence(0f, generation));
        }

        private void StartResetSequence(float delay)
        {
            CancelResetSequence();
            resetSequence = StartCoroutine(ResetSequence(delay, resetSequenceGeneration));
        }

        private void CancelResetSequence()
        {
            resetSequenceGeneration++;
            if (resetSequence != null) StopCoroutine(resetSequence);
            resetSequence = null;
        }

        private bool IsCurrentReset(int generation) => generation == resetSequenceGeneration && hasExploded && isActiveAndEnabled;

        void GenerateFragments()
        {
            activeFragments.Clear();
            if (activeFragments.Capacity < cachedFragments.Length) activeFragments.Capacity = cachedFragments.Length;
            fragmentMaterial.mainTexture = sr.sprite.texture;
            fragmentMaterial.color = sr.color;
            for (int i = 0; i < cachedFragments.Length; i++)
                activeFragments.Add(CreateFragment(cachedFragments[i], cachedMeshes[i], cachedColliderPaths[i]));
        }

        private FragmentInstance CreateFragment(FragmentData data, Mesh mesh, Vector2[][] colliderPath,
            GameObject existing = null, bool ownsMesh = false)
        {
            GameObject piece = existing != null ? existing : fragmentPool.GetFragment();
            var rb = piece.GetComponent<Rigidbody2D>();
            var box = piece.GetComponent<BoxCollider2D>();
            var polygon = piece.GetComponent<PolygonCollider2D>();

            // Remove the old fixtures before changing body state or replacing any polygon paths.
            rb.simulated = false;
            box.enabled = false;
            polygon.enabled = false;
            if (rb.bodyType != RigidbodyType2D.Dynamic) rb.bodyType = RigidbodyType2D.Dynamic;

            Vector2 center = data.Pivot;
            if (sr.flipX) center.x = -center.x;
            if (sr.flipY) center.y = -center.y;
            piece.transform.SetPositionAndRotation(sr.transform.TransformPoint(center), sr.transform.rotation);
            Vector3 scale = sr.transform.lossyScale;
            scale.x *= sr.flipX ? -1f : 1f; scale.y *= sr.flipY ? -1f : 1f;
            piece.transform.localScale = scale;
            piece.tag = fragmentTag;
            int fragmentLayer = LayerMask.NameToLayer(fragmentLayerName);
            piece.layer = fragmentLayer >= 0 ? fragmentLayer : gameObject.layer;
            ConfigureCollider(piece, data, colliderPath);
            rb.mass = materialProfile != null ? materialProfile.mass : 1f;
            rb.gravityScale = materialProfile != null ? materialProfile.gravityScale : 1f;
            rb.linearDamping = materialProfile != null ? materialProfile.linearDamping : 0f;
            rb.angularDamping = materialProfile != null ? materialProfile.angularDamping : 0.05f;
            float angularVelocity = materialProfile != null ? Random.Range(-materialProfile.angularSpeed, materialProfile.angularSpeed) : 0f;
            piece.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = piece.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = fragmentMaterial;
            renderer.sortingLayerID = sr.sortingLayerID;
            renderer.sortingOrder = sr.sortingOrder;
            renderer.SetPropertyBlock(null);
            Vector2 origin = pendingImpact.HasValue ? pendingImpact.Value.Position : (Vector2)sr.bounds.center;
            Vector2 direction = pendingImpact.HasValue && pendingImpact.Value.Direction.sqrMagnitude > 0f
                ? pendingImpact.Value.Direction.normalized : ((Vector2)piece.transform.position - origin).normalized;
            float force = pendingImpact.HasValue ? pendingImpact.Value.Force :
                (materialProfile != null ? materialProfile.explosionForce : explosionForce);
            bool lightweight = selectedPhysicsMode != FragmentPhysicsMode.Rigidbody2D;
            Vector2 velocity = direction * force / rb.mass;
            piece.SetActive(true);
            rb.simulated = !lightweight;
            rb.linearVelocity = velocity;
            rb.angularVelocity = angularVelocity;
            return new FragmentInstance { go = piece, data = data, mesh = mesh, ownsMesh = ownsMesh,
                targetPos = piece.transform.position, targetRotation = piece.transform.rotation, rb = rb, renderer = renderer,
                originalScale = scale, lightweight = lightweight, gravity = rb.gravityScale, drag = rb.linearDamping, angularDrag = rb.angularDamping,
                lifetime = materialProfile != null ? materialProfile.lifetime : fragmentLifetime,
                fadeDuration = materialProfile != null ? materialProfile.fadeDuration : 0f,
                scaleDuration = materialProfile != null ? materialProfile.scaleDownDuration : 0f,
                motion = new FragmentMotion { Position = piece.transform.position, Rotation = piece.transform.eulerAngles.z,
                    Lifetime = materialProfile != null ? materialProfile.lifetime : fragmentLifetime,
                    Velocity = velocity, AngularVelocity = angularVelocity } };
        }

        void ConfigureCollider(GameObject piece, FragmentData data, Vector2[][] path)
        {
            var box = piece.GetComponent<BoxCollider2D>();
            var polygon = piece.GetComponent<PolygonCollider2D>();
            box.enabled = false;
            polygon.enabled = false;
            box.sharedMaterial = polygon.sharedMaterial = materialProfile != null ? materialProfile.physicsMaterial : null;
            box.size = data.Bounds.size;
            box.offset = data.Bounds.center - data.Pivot;
            box.isTrigger = polygon.isTrigger = isTrigger;
            if (fragmentColliderType == ColliderType.Polygon)
            {
                ValidateColliderPaths(path);
                polygon.pathCount = path.Length;
                for (int i = 0; i < path.Length; i++) polygon.SetPath(i, path[i]);
                polygon.offset = Vector2.zero;
            }
            box.enabled = fragmentColliderType == ColliderType.Box;
            polygon.enabled = fragmentColliderType == ColliderType.Polygon;
        }

        private static void ValidateColliderPaths(Vector2[][] paths)
        {
            if (paths == null || paths.Length == 0) throw new System.ArgumentException("Polygon collider requires at least one geometry path.");
            for (int pathIndex = 0; pathIndex < paths.Length; pathIndex++)
            {
                Vector2[] points = paths[pathIndex];
                if (points == null || points.Length < 3) throw new System.ArgumentException("Polygon collider paths need at least three vertices.");
                for (int i = 0; i < points.Length; i++)
                    if (!ImpactData.Finite(points[i].x) || !ImpactData.Finite(points[i].y))
                        throw new System.ArgumentException("Polygon collider paths must contain finite coordinates.");
                float area = PolygonGeometry.Area(points);
                if (!ImpactData.Finite(area) || area < 1e-10f)
                    throw new System.ArgumentException("Polygon collider paths must have nonzero area.");
            }
        }

        private void ReturnFragment(FragmentInstance fragment)
        {
            if (fragment.go != null && fragmentPool != null) fragmentPool.ReturnFragment(fragment.go);
            if (fragment.ownsMesh) ReleaseObject(fragment.mesh);
        }
        // ResetSequence
        private IEnumerator ResetSequence(float delay, int generation)
        {
            if (delay > 0f) yield return new WaitForSeconds(delay);
            if (!IsCurrentReset(generation)) yield break;
            if (!reassembleEventSent)
            {
                reassembleEventSent = true;
                RaiseReassembleRequested();
                if (!IsCurrentReset(generation)) yield break;
            }
            reassembling = true;

            // Reassembly moves fragments by Transform. Remove physics fixtures first so no
            // body-type change or fixture recreation tessellates a moving pooled polygon.
            for (int i = 0; i < activeFragments.Count; i++)
            {
                FragmentInstance frag = activeFragments[i];
                if (frag.go == null) continue;
                var polygon = frag.go.GetComponent<PolygonCollider2D>();
                var box = frag.go.GetComponent<BoxCollider2D>();
                if (polygon != null) polygon.enabled = false;
                if (box != null) box.enabled = false;
                if (frag.rb != null)
                {
                    frag.rb.simulated = false;
                    frag.rb.linearVelocity = Vector2.zero;
                    frag.rb.angularVelocity = 0f;
                }
            }

            float elapsed = 0;
            while (elapsed < 1f)
            {
                if (!IsCurrentReset(generation)) yield break;
                elapsed += Time.deltaTime * Mathf.Max(0.01f, reassembleSpeed);
                foreach (var frag in activeFragments)
                {
                    if (frag.go != null && frag.go.activeInHierarchy && frag.rb != null && frag.renderer != null)
                    {
                        frag.go.transform.position = Vector3.Lerp(frag.go.transform.position, frag.targetPos, elapsed);
                        frag.go.transform.rotation = Quaternion.Slerp(frag.go.transform.rotation, frag.targetRotation, elapsed);
                        frag.go.transform.localScale = Vector3.Lerp(frag.go.transform.localScale, frag.originalScale, elapsed);
                        frag.renderer.SetPropertyBlock(null);
                    }
                }
                yield return null;
            }

            if (!IsCurrentReset(generation)) yield break;

            foreach (var frag in activeFragments) ReturnFragment(frag);
            sr.enabled = rendererWasEnabled;
            if (mainCollider != null)
            {
                mainCollider.enabled = false;
                mainCollider.isTrigger = colliderWasTrigger;
                mainCollider.enabled = colliderWasEnabled;
            }
            if (sourceBody != null) sourceBody.simulated = sourceWasSimulated;
            wasInside = predictiveOverride = false;
            activeFragments.Clear();
            reassembleEventSent = false;
            hasExploded = false;
            reassembling = false;
            resetSequence = null;
            RaiseRestored();
        }

        /// <summary>Prepares reusable grid geometry. Rebuilds only when the sprite or grid changes.</summary>
        public void GenerateCache()
        {
            Initialize();
            if (hasExploded) throw new System.InvalidOperationException("Restore the object before regenerating its geometry.");
            if (sr == null || sr.sprite == null || sr.sharedMaterial == null)
                throw new System.InvalidOperationException("Assign a SpriteRenderer with a sprite and material before generating.");
            if (pendingGeometry != null) { InstallGeometry(pendingGeometry); return; }
            if (sr.sprite.packed && sr.sprite.packingMode == SpritePackingMode.Tight)
                throw new System.InvalidOperationException("Disable Tight Packing in the sprite atlas before generating grid geometry.");
            if (cachedSprite == sr.sprite && cachedSourceMaterial == sr.sharedMaterial && cachedColumns == columns && cachedRows == rows && cachedJitter == jitter && cachedSeed == fractureSeed &&
                cachedSprite != null) return;
            InstallGeometry(new GridFractureSource(columns, rows, Mathf.Clamp(jitter, 0f, 0.49f), fractureSeed).Generate(sr.sprite));
            cachedSprite = sr.sprite; cachedSourceMaterial = sr.sharedMaterial;
            cachedColumns = columns; cachedRows = rows; cachedJitter = jitter; cachedSeed = fractureSeed;
        }

        private void InstallGeometry(FragmentData[] fragments)
        {
            var meshes = new Mesh[fragments.Length];
            var paths = new Vector2[fragments.Length][][];
            Material material = null;
            try
            {
                for (int i = 0; i < fragments.Length; i++)
                {
                    meshes[i] = FragmentMeshBuilder.Build(fragments[i]);
                    paths[i] = FragmentMeshBuilder.ColliderPaths(fragments[i]);
                }
                material = new Material(sr.sharedMaterial) { hideFlags = HideFlags.DontSave };
            }
            catch
            {
                foreach (Mesh mesh in meshes) ReleaseObject(mesh);
                ReleaseObject(material);
                throw;
            }
            ReleaseCache();
            cachedFragments = fragments; cachedMeshes = meshes; cachedColliderPaths = paths; fragmentMaterial = material;
        }
        protected virtual void OnDisable()
        {
            CancelResetSequence();
            StopAllCoroutines();
            foreach (var fragment in activeFragments) ReturnFragment(fragment);
            activeFragments.Clear();
            if (!hasExploded) return;
            if (sr != null) sr.enabled = rendererWasEnabled;
            if (mainCollider != null) { mainCollider.enabled = colliderWasEnabled; mainCollider.isTrigger = colliderWasTrigger; }
            if (sourceBody != null) sourceBody.simulated = sourceWasSimulated;
            hasExploded = false;
            reassembling = false;
            reassembleEventSent = false;
            wasInside = predictiveOverride = false;
        }

        protected virtual void OnDestroy()
        {
            ReleaseCache();
        }

        private void ReleaseCache()
        {
            if (cachedMeshes != null) foreach (var mesh in cachedMeshes) ReleaseObject(mesh);
            ReleaseObject(fragmentMaterial);
            cachedMeshes = null; cachedFragments = null; cachedColliderPaths = null; cachedSprite = null; fragmentMaterial = null; cachedSourceMaterial = null;
        }

        private static void ReleaseObject(Object value)
        {
            if (value == null) return;
            if (Application.isPlaying) Destroy(value); else DestroyImmediate(value);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, new Vector2(transform.localScale.x * detectionBoxSize.x, transform.localScale.y * detectionBoxSize.y));
        }
    }
}
