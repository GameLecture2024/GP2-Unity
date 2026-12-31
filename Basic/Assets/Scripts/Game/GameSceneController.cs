using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace MiningGame
{
    public class GameSceneController : MonoBehaviour
    {
        [Header("References")]
        public MiningInputReader inputReader;
        public PickaxeRangeVisualizer rangeVisualizer;
        public Sprite oreSprite;
        public Transform mineFieldParent;

        [Header("HUD UI")]
        public TMP_Text timerText;
        public TMP_Text sessionGoldText;
        public TMP_Text statsText;

        [Header("Spawn Settings")]
        public int targetOreCount = 8;
        public Vector2 spawnMin = new Vector2(-6.5f, -3.5f);
        public Vector2 spawnMax = new Vector2(6.5f, 2.8f);

        private readonly List<OreNode> _activeOres = new List<OreNode>();
        private float _remainingTime;
        private int _sessionGold;
        private bool _isPlaying;
        private Camera _mainCam;

        private void Awake()
        {
            _mainCam = Camera.main;
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.OnLeftClick += HandleMineClick;
            }
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.OnLeftClick -= HandleMineClick;
            }
        }

        private void Start()
        {
            AudioListener.volume = GameSessionData.MasterVolume;
            BeginSession();
        }

        public void BeginSession()
        {
            ClearOres();
            _remainingTime = GameSessionData.GetMaxTime();
            _sessionGold = 0;
            _isPlaying = true;

            if (rangeVisualizer != null)
            {
                rangeVisualizer.SetVisible(true);
                rangeVisualizer.SetRange(GameSessionData.GetPickaxeRange());
            }

            for (int i = 0; i < targetOreCount; i++)
            {
                SpawnOre();
            }

            UpdateHUD();
        }

        private void Update()
        {
            if (!_isPlaying) return;

            _remainingTime -= Time.deltaTime;
            if (_remainingTime <= 0f)
            {
                _remainingTime = 0f;
                EndSession();
                return;
            }

            if (_mainCam != null && inputReader != null && rangeVisualizer != null)
            {
                Vector2 screenPos = inputReader.ScreenPosition;
                Vector3 worldPos = _mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
                rangeVisualizer.SetWorldPosition(worldPos);
            }

            UpdateHUD();
        }

        private void HandleMineClick(Vector2 screenPos)
        {
            if (!_isPlaying || _mainCam == null) return;

            Vector3 worldPos = _mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            Vector2 clickPoint = new Vector2(worldPos.x, worldPos.y);
            float radius = GameSessionData.GetPickaxeRange();
            float damage = GameSessionData.GetPickaxePower();

            Collider2D[] hits = Physics2D.OverlapCircleAll(clickPoint, radius);
            for (int i = 0; i < hits.Length; i++)
            {
                OreNode ore = hits[i].GetComponent<OreNode>();
                if (ore != null)
                {
                    ore.TakeDamage(damage);
                }
            }
        }

        private void SpawnOre()
        {
            GameObject go = new GameObject("OreNode");
            if (mineFieldParent != null) go.transform.SetParent(mineFieldParent);

            float x = UnityEngine.Random.Range(spawnMin.x, spawnMax.x);
            float y = UnityEngine.Random.Range(spawnMin.y, spawnMax.y);
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(0.9f, 0.9f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = oreSprite != null ? oreSprite : CreateFallbackCircleSprite();
            sr.sortingOrder = 2;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            OreNode node = go.AddComponent<OreNode>();
            int tier = UnityEngine.Random.Range(0, 3);
            if (tier == 0)
                node.Initialize(20f, 10, new Color(0.65f, 0.72f, 0.80f));
            else if (tier == 1)
                node.Initialize(40f, 25, new Color(1.0f, 0.82f, 0.20f));
            else
                node.Initialize(70f, 50, new Color(0.25f, 0.88f, 0.95f));

            node.OnMined += HandleOreMined;
            _activeOres.Add(node);
        }

        private Sprite CreateFallbackCircleSprite()
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = size * 0.5f;
            float radius = size * 0.48f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void HandleOreMined(OreNode minedOre)
        {
            _sessionGold += minedOre.RewardGold;
            _activeOres.Remove(minedOre);
            SpawnOre();
            UpdateHUD();
        }

        private void EndSession()
        {
            _isPlaying = false;
            if (rangeVisualizer != null)
            {
                rangeVisualizer.SetVisible(false);
            }
            ClearOres();

            GameSessionData.LastEarnedGold = _sessionGold;
            GameSessionData.TotalGold += _sessionGold;

            SceneManager.LoadScene(GameSessionData.ResultSceneName);
        }

        private void ClearOres()
        {
            for (int i = _activeOres.Count - 1; i >= 0; i--)
            {
                if (_activeOres[i] != null)
                {
                    Destroy(_activeOres[i].gameObject);
                }
            }
            _activeOres.Clear();
        }

        private void UpdateHUD()
        {
            if (timerText != null) timerText.text = $"TIME: {_remainingTime:F1}s";
            if (sessionGoldText != null) sessionGoldText.text = $"ORE: {_sessionGold} G";
            if (statsText != null)
            {
                statsText.text = $"ATK: {GameSessionData.GetPickaxePower():F0} | RNG: {GameSessionData.GetPickaxeRange():F2}";
            }
        }
    }
}
