using UnityEngine;
using SigmaRunner.Gameplay.Systems;

namespace SigmaRunner.Gameplay.Enemies
{
    public abstract class EnemyBase : MonoBehaviour
    {
        public abstract void Tick(float dt);
    }

    public class AntiSigma : EnemyBase
    {
        [SerializeField] private float detectRadius = 6f;
        [SerializeField] private float speed = 8f;
        [SerializeField] private float damage = 10f;

        private Transform _player;

        private void Start()
        {
            _player = FindObjectOfType<SigmaRunner.Gameplay.Player.PlayerController>()?.transform;
        }

        private void Update() => Tick(Time.deltaTime);

        public override void Tick(float dt)
        {
            if (_player == null) return;
            float dist = Vector3.Distance(transform.position, _player.position);
            if (dist < detectRadius)
            {
                Vector3 dir = (_player.position - transform.position).normalized;
                transform.position += new Vector3(dir.x, 0f, dir.z) * speed * dt;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<SigmaRunner.Gameplay.Player.PlayerController>() == null) return;
            FindObjectOfType<GameManager>()?.OnHit(damage);
            // Отброс — символично: сдвинуть по X
            var rb = other.attachedRigidbody;
            if (rb != null) rb.AddForce(Vector3.right * 3f, ForceMode.VelocityChange);
        }
    }

    public class MemeHater : EnemyBase
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private float damage = 15f;
        private Vector3 _dir;

        private void Start()
        {
            _dir = new Vector3(Random.Range(-1f,1f),0, Random.Range(0.5f,1f)).normalized;
        }

        private void Update() => Tick(Time.deltaTime);

        public override void Tick(float dt)
        {
            transform.position += _dir * speed * dt;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<SigmaRunner.Gameplay.Player.PlayerController>() == null) return;
            FindObjectOfType<GameManager>()?.OnHit(damage);
            // Убегает вперёд
            _dir = new Vector3(0,0,1);
        }
    }

    public class Toxic : EnemyBase
    {
        [SerializeField] private float hopSpeed = 9f;
        [SerializeField] private float hopAmplitude = 2.5f;
        [SerializeField] private float damage = 5f;

        private float _phase;

        private void Update() => Tick(Time.deltaTime);

        public override void Tick(float dt)
        {
            _phase += dt * 2.2f;
            float x = Mathf.Sin(_phase) * hopAmplitude;
            transform.position += new Vector3(x, 0f, 1f) * hopSpeed * dt;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<SigmaRunner.Gameplay.Player.PlayerController>() == null) return;
            var gm = FindObjectOfType<GameManager>();
            gm?.OnHit(damage);
            // Дебаф — в прототипе можно симулировать ускоренным дреном через OnCringeTick, оставить как TODO
        }
    }
}