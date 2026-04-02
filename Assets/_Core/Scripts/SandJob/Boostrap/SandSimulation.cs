using UnityEngine;
using Sirenix.OdinInspector;
using SandJob.Data;
using SandJob.Management;
using SandJob.Entities.Domain;
using SandJob.Entities.Visual;

namespace SandJob.Boostrap
{
    /// <summary>
    /// Thin bootstrap for the sand simulation system.
    /// Orchestrates all core modules: Grid, Physics, Rendering, Analytics, Input, Debug.
    /// </summary>
    public class SandSimulation : MonoBehaviour
    {
        //references
        [SerializeField] private MeshRenderer displayRenderer;
        [SerializeField] private SandDataAsset sandData;
        [SerializeField] private SimulationSettings settings;

        //runtime state
        [ShowInInspector, ReadOnly] private int particleCount;
        [ShowInInspector, TableList(IsReadOnly = true)] private System.Collections.Generic.List<ColorStat> displayColorStats;

        // Core modules
        private SandGrid grid;
        private SimulationProcessor simulationProcessor;
        private SandRenderer gridRenderer;
        private ColorStatsTracker colorStats;
        private InteractionManager interactionManager;
        private DebugTools debugTools;

        public SandDataAsset SandData => sandData;

        void Start()
        {
            // Validate setup
            if (displayRenderer == null)
            {
                Debug.LogError("[SandSimulation] Missing displayRenderer");
                enabled = false;
                return;
            }

            if (settings == null)
            {
                Debug.LogWarning("[SandSimulation] No SimulationSettings assigned, creating default");
                settings = ScriptableObject.CreateInstance<SimulationSettings>();
            }

            if (!Init(sandData))
            {
                enabled = false;
            }
        }

        public bool Init(SandDataAsset inputData)
        {
            if (inputData == null)
            {
                Debug.LogError("[SandSimulation] Missing SandDataAsset reference");
                return false;
            }

            if (!inputData.IsValid)
            {
                Debug.LogError("[SandSimulation] SandDataAsset is invalid. Ensure width/height and particle array length are correct");
                return false;
            }

            if (grid != null)
            {
                grid.Dispose();
            }

            if (gridRenderer != null)
            {
                gridRenderer.Dispose();
            }

            int width = inputData.Width;
            int height = inputData.Height;

            // Initialize grid
            grid = new SandGrid(width, height);

            Particle[] particles = inputData.Particles;
            for (int i = 0; i < particles.Length; i++)
            {
                grid.SetParticleByIndex(i, particles[i]);
            }

            // Initialize modules
            simulationProcessor = new SimulationProcessor(grid, settings.diagonalSlideChancePercent, settings.randomizeScanDirection, settings.randomSeed);
            gridRenderer = new SandRenderer(displayRenderer, grid, width, height);
            colorStats = new ColorStatsTracker(grid, settings.colorStatsTolerance);
            int interactionUpscale = Mathf.Max(1, inputData.BakedUpscaleMultiplier);
            interactionManager = new InteractionManager(grid, displayRenderer, settings.eraseBrushRadius, settings.eraseColorMatchThreshold, interactionUpscale);
            debugTools = new DebugTools(grid, colorStats);

            displayColorStats = new System.Collections.Generic.List<ColorStat>(inputData.InitialColorStats);
            particleCount = inputData.TotalParticles;

            Debug.Log($"[SandSimulation] Initialized from SandDataAsset with {inputData.TotalParticles} particles (grid: {width}x{height}, baked upscale: {interactionUpscale}x)");

            // Initial render and stats
            gridRenderer.RenderGrid(default);
            colorStats.ColorStatsDirty = true;
            colorStats.UpdateStats();
            displayColorStats = colorStats.ColorStats;
            particleCount = colorStats.RemainingParticles;

            return true;
        }

        void Update()
        {
            if (grid == null || !grid.IsCreated)
                return;

            // Debug: Clear all hotkey
            if (settings.enableDebugClearAllHotkey && Input.GetKeyDown(settings.debugClearAllKey))
            {
                debugTools.ClearAllParticles(settings.emptyCellColor);
                gridRenderer.RenderGrid(default);
                return;
            }

            // Run simulation
            bool gridChanged = simulationProcessor.Simulate(settings.simulationSubsteps, (uint)Time.frameCount, out var gridChangedRef);

            // Render results
            gridRenderer.RenderGrid(default);

            // Update color stats if grid changed
            if (gridChanged)
            {
                colorStats.ColorStatsDirty = true;
            }

            if (settings.enableLiveColorStats && colorStats.ColorStatsDirty)
            {
                colorStats.UpdateStats();
            }

            particleCount = colorStats.RemainingParticles;

            gridChangedRef.Dispose();
        }

        void OnDestroy()
        {
            if (grid != null)
            {
                grid.Dispose();
            }

            if (gridRenderer != null)
            {
                gridRenderer.Dispose();
            }
        }

        /// <summary>
        /// Public API: Erase sand from world ray (called by Bucket).
        /// </summary>
        public bool TryEraseFromWorldRay(Ray ray, float maxDistance, bool justCheckLowestRow = false)
        {
            if (interactionManager == null || grid == null || !grid.IsCreated)
                return false;

            bool erased = interactionManager.TryEraseFromWorldRay(ray, maxDistance, justCheckLowestRow);
            if (erased)
            {
                colorStats.ColorStatsDirty = true;
                particleCount = debugTools.CountParticles();
            }

            return erased;
        }

        /// <summary>
        /// Public API: Erase matching-color sand from world ray (called by Bucket).
        /// </summary>
        public bool TryEraseByColorFromWorldRay(Ray ray, float maxDistance, Color32 targetColor, bool justCheckLowestRow = false)
        {
            if (interactionManager == null || grid == null || !grid.IsCreated)
                return false;

            bool erased = interactionManager.TryEraseByColorFromWorldRay(ray, maxDistance, targetColor, justCheckLowestRow);
            if (erased)
            {
                colorStats.ColorStatsDirty = true;
                particleCount = debugTools.CountParticles();
            }

            return erased;
        }

        [Button("Clear All")]
        public void ClearAll() => debugTools.ClearAllParticles(settings.emptyCellColor);

        [Button("Count Particles")]
        public void CountParticles() => debugTools.CountParticles();

        [Button("Update Color Stats")]
        public void UpdateColorStats() => debugTools.ForceStatsUpdate();
    }
}