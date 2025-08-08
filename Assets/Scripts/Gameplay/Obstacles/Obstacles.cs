using UnityEngine;
using SigmaRunner.Gameplay.Systems;
using SigmaRunner.Core;

namespace SigmaRunner.Gameplay.Obstacles
{
    public class Barrier : MonoBehaviour
    {
        [SerializeField] private float damage = 10f;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<SigmaRunner.Gameplay.Player.PlayerController>() == null) return;
            FindObjectOfType<GameManager>()?.OnHit(damage);
        }
    }

    public class Pendulum : MonoBehaviour
    {
        [SerializeField] private float damage = 15f;
        [SerializeField] private float swingAmplitude = 2.5f;
        [SerializeField] private float swingSpeed = 1.5f;
        private Vector3 _startPos;

        private void Start() => _startPos = transform.position;
        private void Update()
        {
            float x = Mathf.Sin(Time.time * swingSpeed) * swingAmplitude;
            transform.position = _startPos + new Vector3(x, 0f, 0f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<SigmaRunner.Gameplay.Player.PlayerController>() == null) return;
            FindObjectOfType<GameManager>()?.OnHit(damage);
        }
    }

    public class CringeZone : MonoBehaviour
    {
        private void OnTriggerStay(Collider other)
        {
            if (other.GetComponent<SigmaRunner.Gameplay.Player.PlayerController>() == null) return;
            FindObjectOfType<GameManager>()?.OnCringeTick(Time.deltaTime);
        }
    }
}