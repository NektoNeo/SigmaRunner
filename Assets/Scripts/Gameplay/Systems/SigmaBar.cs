using System;
using UnityEngine;
using SigmaRunner.Core;

namespace SigmaRunner.Gameplay.Systems
{
    public class SigmaBar : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        public float Value { get; private set; }
        public bool IsSigmaMode { get; private set; }

        public event Action<float> OnChanged;           // value 0..100
        public event Action OnHalfwayReached;           // 50%
        public event Action OnSigmaStart, OnSigmaEnd;   // 100% start + end

        private void Start()
        {
            Value = config.sigmaStart;
            OnChanged?.Invoke(Value);
        }

        public void Add(float v)
        {
            if (IsSigmaMode) return;
            float prev = Value;
            Value = Mathf.Clamp(Value + v, 0f, config.sigmaMax);
            if (prev < 50f && Value >= 50f) OnHalfwayReached?.Invoke();
            OnChanged?.Invoke(Value);
            if (Value >= config.sigmaMax) StartSigmaMode();
        }

        public void Sub(float v)
        {
            if (IsSigmaMode) return; // неуязвимость
            Value = Mathf.Clamp(Value - v, 0f, config.sigmaMax);
            OnChanged?.Invoke(Value);
        }

        private void StartSigmaMode()
        {
            if (IsSigmaMode) return;
            IsSigmaMode = true;
            OnSigmaStart?.Invoke();
            Invoke(nameof(EndSigmaMode), config.sigmaModeSeconds);
        }

        private void EndSigmaMode()
        {
            IsSigmaMode = false;
            Value = Mathf.Clamp(config.sigmaAfterModeRollback, 0f, config.sigmaMax);
            OnChanged?.Invoke(Value);
            OnSigmaEnd?.Invoke();
        }
    }
}