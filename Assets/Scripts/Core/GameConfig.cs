using UnityEngine;

namespace SigmaRunner.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "SigmaRunner/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Player Movement")]
        public float forwardSpeed = 10f;
        public float xSpeed = 12f;
        public float trackHalfWidth = 5f;
        public float bobbingAmplitude = 0.15f;
        public float bobbingFrequency = 2.0f;

        [Header("Sigma")]
        public float sigmaStart = 25f;
        public float sigmaMax = 100f;
        public float cringeDrainPerSecond = 2f;
        public float barrierDamage = 10f;
        public float pendulumDamage = 15f;
        public float stunDuration = 0.6f;

        [Header("Buffs")]
        public float likeValue = 5f;
        public float ultraValue = 20f;
        public float ultraSpeedBoost = 1.2f;
        public float ultraInvulnSeconds = 1.5f;

        [Header("Combo")]
        public int combo2Threshold = 3;
        public int combo3Threshold = 6;
        public float comboWindowSeconds = 4f;

        [Header("Sigma Mode")]
        public float sigmaModeSeconds = 5f;
        public float sigmaAfterModeRollback = 50f; // %
    }
}