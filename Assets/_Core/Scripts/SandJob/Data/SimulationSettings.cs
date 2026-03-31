using UnityEngine;
using Sirenix.OdinInspector;

namespace SandJob.Data
{
    [CreateAssetMenu(fileName = "SimulationSettings", menuName = "SandJob/Simulation Settings")]
    public class SimulationSettings : ScriptableObject
    {
        [Title("Simulation Settings")]
        [SerializeField, Range(1, 8)] public int simulationSubsteps = 2;
        [SerializeField, Range(0, 100)] public int diagonalSlideChancePercent = 100;
        [SerializeField] public bool randomizeScanDirection = true;
        [SerializeField] public int randomSeed = 12345;

        [Title("Initialization Settings")]
        [SerializeField, Range(1, 8)] public int upscaleMultiplier = 1;

        [Title("Input Settings")]
        [SerializeField, Range(1, 12)] public int eraseBrushRadius = 2;

        [Title("Color Management")]
        [SerializeField] public Color32 emptyCellColor = new Color32(0, 0, 0, 0);
        [SerializeField, Range(0, 255)] public byte eraseColorMatchThreshold = 30;

        [Title("Live Color Stats")]
        [SerializeField] public bool enableLiveColorStats = true;
        [SerializeField, Range(1, 64)] public byte colorStatsTolerance = 16;

        [Title("Debug")]
        [SerializeField] public bool enableDebugClearAllHotkey;
        [SerializeField] public KeyCode debugClearAllKey = KeyCode.C;
    }
}