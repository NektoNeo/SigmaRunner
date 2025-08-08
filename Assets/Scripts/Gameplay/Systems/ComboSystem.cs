using System;
using UnityEngine;
using SigmaRunner.Core;

namespace SigmaRunner.Gameplay.Systems
{
    public class ComboSystem : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        private int _chain;
        private float _timer;

        public int Chain => _chain;
        public int Level
        {
            get
            {
                if (_chain >= config.combo3Threshold) return 3;
                if (_chain >= config.combo2Threshold) return 2;
                return 1;
            }
        }
        public float Multiplier => Level == 3 ? 3f : (Level == 2 ? 2f : 1f);

        public event Action<int, float> OnChanged; // (chain, multiplier)

        private void Update()
        {
            if (_chain > 0)
            {
                _timer -= Time.deltaTime;
                if (_timer <= 0f) ResetCombo();
            }
        }

        public void OnBuffPicked()
        {
            _chain++;
            _timer = config.comboWindowSeconds;
            OnChanged?.Invoke(_chain, Multiplier);
        }

        public void OnHit()
        {
            ResetCombo();
        }

        private void ResetCombo()
        {
            _chain = 0;
            _timer = 0f;
            OnChanged?.Invoke(_chain, 1f);
        }
    }
}