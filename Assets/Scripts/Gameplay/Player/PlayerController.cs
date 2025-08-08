using UnityEngine;
using SigmaRunner.Input;
using SigmaRunner.Core;

namespace SigmaRunner.Gameplay.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private MonoBehaviour inputReaderComponent;
        private IInputReader _input;

        private float _phase;
        private float _sigmaSpeedBoost = 1f;

        private void Awake()
        {
            _input = inputReaderComponent as IInputReader;
            if (_input == null)
                Debug.LogError("InputReaderComponent must implement IInputReader");
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            // Forward
            transform.position += Vector3.forward * (config.forwardSpeed * _sigmaSpeedBoost * dt);

            // Horizontal
            float x = transform.position.x + _input.Horizontal * config.xSpeed * dt;
            x = Mathf.Clamp(x, -config.trackHalfWidth, config.trackHalfWidth);
            transform.position = new Vector3(x, transform.position.y, transform.position.z);

            // Bobbing
            _phase += dt * config.bobbingFrequency * Mathf.PI * 2f;
            float y = 1.2f + Mathf.Sin(_phase) * config.bobbingAmplitude;
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
        }

        public void SetSpeedBoost(float factor, float seconds)
        {
            if (factor <= 0f) factor = 1f;
            _sigmaSpeedBoost = factor;
            CancelInvoke(nameof(ResetSpeed));
            if (seconds > 0f) Invoke(nameof(ResetSpeed), seconds);
        }

        private void ResetSpeed() => _sigmaSpeedBoost = 1f;
    }
}