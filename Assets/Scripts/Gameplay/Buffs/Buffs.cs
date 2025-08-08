using UnityEngine;
using SigmaRunner.Gameplay.Systems;

namespace SigmaRunner.Gameplay.Buffs
{
    public abstract class BuffBase : MonoBehaviour
    {
        [SerializeField] protected float value = 5f;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<SigmaRunner.Gameplay.Player.PlayerController>() == null) return;
            Apply(other);
            Destroy(gameObject);
        }

        protected abstract void Apply(Collider player);
    }

    public class LikeBuff : BuffBase
    {
        protected override void Apply(Collider player)
        {
            FindObjectOfType<GameManager>()?.OnBuff(value);
        }
    }

    public class UltraBuff : BuffBase
    {
        [SerializeField] private float speedFactor = 1.2f;
        [SerializeField] private float invulnSeconds = 1.5f;

        protected override void Apply(Collider player)
        {
            var gm = FindObjectOfType<GameManager>();
            gm?.OnBuff(value);
            gm?.OnUltraSpeed(speedFactor, invulnSeconds);
        }
    }
}