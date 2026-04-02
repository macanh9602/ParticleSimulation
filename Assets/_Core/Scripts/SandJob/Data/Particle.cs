using UnityEngine;

[System.Serializable]
public struct Particle
{
    public byte Type;
    public Color32 Color;
    public int VelocityY;
    public bool IsUpdated;
}