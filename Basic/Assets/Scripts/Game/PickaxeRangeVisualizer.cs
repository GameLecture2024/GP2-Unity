using UnityEngine;

namespace MiningGame
{
    public class PickaxeRangeVisualizer : MonoBehaviour
    {
        private SpriteRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        public void SetRange(float radius)
        {
            float diameter = radius * 2f;
            transform.localScale = new Vector3(diameter, diameter, 1f);
        }

        public void SetWorldPosition(Vector3 worldPos)
        {
            worldPos.z = 0f;
            transform.position = worldPos;
        }

        public void SetVisible(bool visible)
        {
            if (_renderer != null)
            {
                _renderer.enabled = visible;
            }
        }
    }
}
