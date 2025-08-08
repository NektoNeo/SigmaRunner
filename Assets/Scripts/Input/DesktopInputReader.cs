using UnityEngine;

namespace SigmaRunner.Input
{
    public class DesktopInputReader : MonoBehaviour, IInputReader
    {
        [SerializeField] private float sensitivity = 1.4f;
        public bool IsPressed { get; private set; }
        public float Horizontal { get; private set; }

        private float _lastX;
        private bool _dragging;

        private void Update()
        {
            float key = UnityEngine.Input.GetAxisRaw("Horizontal");
            float mouseDelta = UnityEngine.Input.GetAxis("Mouse X");

            if (UnityEngine.Input.GetMouseButton(0))
            {
                if (!_dragging)
                {
                    _dragging = true;
                    _lastX = UnityEngine.Input.mousePosition.x;
                }
                IsPressed = true;
                float delta = mouseDelta;
                Horizontal = Mathf.Clamp(delta * sensitivity, -1f, 1f);
            }
            else
            {
                _dragging = false;
                IsPressed = false;
                Horizontal = 0f;
            }

            // Клавиатура/геймпад имеют приоритет, если нажаты
            if (Mathf.Abs(key) > 0.01f)
            {
                Horizontal = Mathf.Clamp(key, -1f, 1f);
                IsPressed = true;
            }
        }
    }
}