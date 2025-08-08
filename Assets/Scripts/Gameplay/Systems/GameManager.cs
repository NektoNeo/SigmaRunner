using UnityEngine;
using SigmaRunner.Core;
using SigmaRunner.Gameplay.Player;

namespace SigmaRunner.Gameplay.Systems
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private SigmaBar sigma;
        [SerializeField] private ComboSystem combo;
        [SerializeField] private PlayerController player;

        private float _score;
        private bool _running = true;

        private void Awake()
        {
            Application.targetFrameRate = 60;
        }

        private void Update()
        {
            if (!_running) return;
            _score += Time.deltaTime * 10f * combo.Multiplier;
        }

        public void OnBuff(float value)
        {
            sigma.Add(value);
            combo.OnBuffPicked();
        }

        public void OnHit(float damage)
        {
            sigma.Sub(damage);
            combo.OnHit();
        }

        public void OnCringeTick(float dt)
        {
            sigma.Sub(config.cringeDrainPerSecond * dt);
        }

        public void OnUltraSpeed(float factor, float seconds)
        {
            player.SetSpeedBoost(factor, seconds);
        }
    }
}