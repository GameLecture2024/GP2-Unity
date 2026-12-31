using System;
using UnityEngine;

namespace MiningGame
{
    public class OreNode : MonoBehaviour
    {
        [SerializeField] private float maxHp = 30f;
        [SerializeField] private int rewardGold = 15;

        private float _currentHp;
        private SpriteRenderer _renderer;
        private Vector3 _baseScale;
        private float _hitFlashTimer;

        public int RewardGold => rewardGold;
        public event Action<OreNode> OnMined;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _baseScale = transform.localScale;
        }

        public void Initialize(float hp, int gold, Color color)
        {
            maxHp = hp;
            _currentHp = hp;
            rewardGold = gold;
            if (_renderer != null)
            {
                _renderer.color = color;
            }
            transform.localScale = _baseScale;
        }

        public void TakeDamage(float damage)
        {
            _currentHp -= damage;
            _hitFlashTimer = 0.08f;

            if (_currentHp <= 0f)
            {
                OnMined?.Invoke(this);
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer -= Time.deltaTime;
                if (GameSessionData.HitEffectEnabled)
                {
                    transform.localScale = _baseScale * 1.15f;
                }
            }
            else
            {
                transform.localScale = Vector3.Lerp(transform.localScale, _baseScale, Time.deltaTime * 15f);
            }
        }
    }
}
