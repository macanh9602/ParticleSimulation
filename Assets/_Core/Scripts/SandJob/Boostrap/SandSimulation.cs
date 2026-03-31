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
        [Header("References")]
        [SerializeField] private MeshRenderer displayRenderer;
        [SerializeField] private Texture2D artWorkTexture;
        [SerializeField] private SimulationSettings settings;

        // Core modules
        private SandGrid grid;
        private GridInitializer gridInitializer;
        private SimulationProcessor simulationProcessor;
        private SandRenderer gridRenderer;
        private ColorStatsTracker colorStats;
        private InteractionManager interactionManager;
        private DebugTools debugTools;

        // Display stats
        [ShowInInspector, ReadOnly] private int particleCount;
        [ShowInInspector, TableList(IsReadOnly = true)] private System.Collections.Generic.List<ColorStat> displayColorStats;

        void Start()
        {
            // Validate setup
            if (artWorkTexture == null || displayRenderer == null)
            {
                Debug.LogError("[SandSimulation] Missing artWorkTexture or displayRenderer");
                enabled = false;
                return;
            }

            if (settings == null)
            {
                Debug.LogWarning("[SandSimulation] No SimulationSettings assigned, creating default");
                settings = ScriptableObject.CreateInstance<SimulationSettings>();
            }

            int width = artWorkTexture.width * settings.upscaleMultiplier;
            int height = artWorkTexture.height * settings.upscaleMultiplier;

            // Initialize grid
            grid = new SandGrid(width, height);

            // Initialize modules
            gridInitializer = new GridInitializer();
            simulationProcessor = new SimulationProcessor(grid, settings.diagonalSlideChancePercent, settings.randomizeScanDirection, settings.randomSeed);
            gridRenderer = new SandRenderer(displayRenderer, grid, width, height);
            colorStats = new ColorStatsTracker(grid, settings.colorStatsTolerance);
            interactionManager = new InteractionManager(grid, displayRenderer, settings.eraseBrushRadius, settings.eraseColorMatchThreshold, settings.upscaleMultiplier);
            debugTools = new DebugTools(grid, colorStats);

            displayColorStats = colorStats.ColorStats;

            // Load artwork into grid with upscaling
            int particlesLoaded = gridInitializer.InitializeFromArtwork(grid, artWorkTexture, settings.upscaleMultiplier);
            Debug.Log($"[SandSimulation] Loaded {particlesLoaded} particles from artwork (upscale: {settings.upscaleMultiplier}x, grid: {width}x{height})");

            // Initial render and stats
            gridRenderer.RenderGrid(default);
            colorStats.ColorStatsDirty = true;
            colorStats.UpdateStats();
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

        [Button("Clear All")]
        public void ClearAll() => debugTools.ClearAllParticles(settings.emptyCellColor);

        [Button("Count Particles")]
        public void CountParticles() => debugTools.CountParticles();

        [Button("Update Color Stats")]
        public void UpdateColorStats() => debugTools.ForceStatsUpdate();
    }
}