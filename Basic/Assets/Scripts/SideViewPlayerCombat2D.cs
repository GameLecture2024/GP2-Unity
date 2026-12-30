using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class SideViewPlayerCombat2D : MonoBehaviour
{
    [Header("Movement & Stats")]
    public float moveSpeed = 6.5f;
    public float jumpForce = 11f;
    public int maxHp = 100;

    [Header("Particle VFX Prefabs")]
    public GameObject playerHitVfxPrefab;
    public GameObject meleeSlashVfxPrefab;
    public GameObject magicProjectileVfxPrefab;
    public GameObject aoeExplosionVfxPrefab;
    public GameObject buffAuraVfxPrefab;

    [Header("LineRenderer VFX Prefabs")]
    public GameObject linearLaserVfxPrefab;
    public GameObject linearLightningVfxPrefab;
    public GameObject circularLoopRingVfxPrefab;

    [Header("Skill Cooldowns")]
    public float meleeCooldown = 0.35f;
    public float projectileCooldown = 0.5f;
    public float aoeCooldown = 1.5f;
    public float laserCooldown = 1.2f;
    public float buffCooldown = 4.0f;

    private int _currentHp;
    private float _facingDir = 1f;
    private bool _isGrounded;
    private bool _isBuffActive;
    private float _buffEndTime;
    private GameObject _activeBuffInstance;

    private float _nextMeleeTime;
    private float _nextProjectileTime;
    private float _nextAoeTime;
    private float _nextLaserTime;
    private float _nextBuffTime;

    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private Color _baseColor;
    private float _hitFlashTimer;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _meleeAction;
    private InputAction _projectileAction;
    private InputAction _aoeAction;
    private InputAction _laserAction;
    private InputAction _buffAction;

    private void Awake()
    {
        _currentHp = maxHp;
        _rb = GetComponent<Rigidbody2D>();
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        _sr = GetComponent<SpriteRenderer>();
        if (_sr != null) _baseColor = _sr.color;

        SetupEmbeddedInputActions();
    }

    private void SetupEmbeddedInputActions()
    {
        _moveAction = new InputAction("Move", InputActionType.Value);
        _moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        _moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");

        _jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        _meleeAction = new InputAction("MeleeSlash", InputActionType.Button, "<Keyboard>/j");
        _meleeAction.AddBinding("<Mouse>/leftButton");

        _projectileAction = new InputAction("MagicProjectile", InputActionType.Button, "<Keyboard>/k");
        _projectileAction.AddBinding("<Mouse>/rightButton");

        _aoeAction = new InputAction("AoEExplosion", InputActionType.Button, "<Keyboard>/l");
        _laserAction = new InputAction("LinearBeam", InputActionType.Button, "<Keyboard>/u");
        _buffAction = new InputAction("BuffAura", InputActionType.Button, "<Keyboard>/i");
    }

    private void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
        _meleeAction.Enable();
        _projectileAction.Enable();
        _aoeAction.Enable();
        _laserAction.Enable();
        _buffAction.Enable();

        _jumpAction.performed += OnJumpPerformed;
        _meleeAction.performed += OnMeleePerformed;
        _projectileAction.performed += OnProjectilePerformed;
        _aoeAction.performed += OnAoePerformed;
        _laserAction.performed += OnLaserPerformed;
        _buffAction.performed += OnBuffPerformed;
    }

    private void OnDisable()
    {
        _jumpAction.performed -= OnJumpPerformed;
        _meleeAction.performed -= OnMeleePerformed;
        _projectileAction.performed -= OnProjectilePerformed;
        _aoeAction.performed -= OnAoePerformed;
        _laserAction.performed -= OnLaserPerformed;
        _buffAction.performed -= OnBuffPerformed;

        _moveAction.Disable();
        _jumpAction.Disable();
        _meleeAction.Disable();
        _projectileAction.Disable();
        _aoeAction.Disable();
        _laserAction.Disable();
        _buffAction.Disable();
    }

    private void Update()
    {
        if (_isBuffActive && Time.time >= _buffEndTime)
        {
            _isBuffActive = false;
            if (_activeBuffInstance != null)
            {
                Destroy(_activeBuffInstance);
            }
        }

        if (_sr != null && _hitFlashTimer > 0f)
        {
            _hitFlashTimer -= Time.deltaTime;
            if (_hitFlashTimer <= 0f)
            {
                _sr.color = _baseColor;
            }
        }
    }

    private void FixedUpdate()
    {
        float moveInput = _moveAction.ReadValue<float>();
        _rb.linearVelocity = new Vector2(moveInput * moveSpeed, _rb.linearVelocity.y);

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            _facingDir = Mathf.Sign(moveInput);
            Vector3 sc = transform.localScale;
            sc.x = Mathf.Abs(sc.x) * _facingDir;
            transform.localScale = sc;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }

    private int GetScaledDamage(int baseDamage)
    {
        return _isBuffActive ? Mathf.RoundToInt(baseDamage * 1.5f) : baseDamage;
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        if (_isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            _isGrounded = false;
        }
    }

    // Skill 1: 근접 검기 (J / 좌클릭)
    private void OnMeleePerformed(InputAction.CallbackContext ctx)
    {
        if (Time.time < _nextMeleeTime) return;
        _nextMeleeTime = Time.time + meleeCooldown;

        Vector3 spawnPos = transform.position + new Vector3(_facingDir * 1.1f, 0f, 0f);
        if (meleeSlashVfxPrefab != null)
        {
            Quaternion rot = _facingDir > 0f ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.Euler(0f, -90f, 0f);
            Instantiate(meleeSlashVfxPrefab, spawnPos, rot);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(spawnPos, 1.4f);
        for (int i = 0; i < hits.Length; i++)
        {
            SideViewEnemy2D enemy = hits[i].GetComponent<SideViewEnemy2D>();
            if (enemy != null)
            {
                enemy.TakeDamage(GetScaledDamage(20));
            }
        }
    }

    // Skill 2: 마법 투사체 (K / 우클릭)
    private void OnProjectilePerformed(InputAction.CallbackContext ctx)
    {
        if (Time.time < _nextProjectileTime) return;
        _nextProjectileTime = Time.time + projectileCooldown;

        if (magicProjectileVfxPrefab != null)
        {
            Vector3 spawnPos = transform.position + new Vector3(_facingDir * 0.9f, 0.1f, 0f);
            GameObject projObj = Instantiate(magicProjectileVfxPrefab, spawnPos, Quaternion.identity);
            MagicProjectile2D proj = projObj.GetComponent<MagicProjectile2D>();
            if (proj != null)
            {
                proj.Launch(_facingDir, GetScaledDamage(25));
            }
        }
    }

    // Skill 3: 폭발 범위기 + 원형 Loop 링 (L)
    private void OnAoePerformed(InputAction.CallbackContext ctx)
    {
        if (Time.time < _nextAoeTime) return;
        _nextAoeTime = Time.time + aoeCooldown;

        Vector3 targetPos = transform.position + new Vector3(_facingDir * 3.5f, -0.2f, 0f);
        float radius = 2.5f;

        if (aoeExplosionVfxPrefab != null)
        {
            Instantiate(aoeExplosionVfxPrefab, targetPos, Quaternion.identity);
        }

        if (circularLoopRingVfxPrefab != null)
        {
            GameObject ringObj = Instantiate(circularLoopRingVfxPrefab, targetPos, Quaternion.identity);
            LineVfxController lineCtrl = ringObj.GetComponent<LineVfxController>();
            if (lineCtrl != null)
            {
                lineCtrl.effectType = LineVfxController.EffectType.CircularLoopRing;
                lineCtrl.targetRadius = radius;
                lineCtrl.isPersistentLoop = false;
                lineCtrl.PlayCircularLoop();
            }
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, radius);
        for (int i = 0; i < hits.Length; i++)
        {
            SideViewEnemy2D enemy = hits[i].GetComponent<SideViewEnemy2D>();
            if (enemy != null)
            {
                enemy.TakeDamage(GetScaledDamage(40));
            }
        }
    }

    // Skill 4: 선형 레이저 / 번개 빔 (U)
    private void OnLaserPerformed(InputAction.CallbackContext ctx)
    {
        if (Time.time < _nextLaserTime) return;
        _nextLaserTime = Time.time + laserCooldown;

        Vector3 startPos = transform.position + new Vector3(_facingDir * 0.7f, 0.1f, 0f);
        float beamLength = 7.5f;
        Vector3 endPos = startPos + new Vector3(_facingDir * beamLength, 0f, 0f);

        GameObject chosenPrefab = _isBuffActive && linearLightningVfxPrefab != null
            ? linearLightningVfxPrefab
            : linearLaserVfxPrefab;

        if (chosenPrefab != null)
        {
            GameObject beamObj = Instantiate(chosenPrefab, startPos, Quaternion.identity);
            LineVfxController lineCtrl = beamObj.GetComponent<LineVfxController>();
            if (lineCtrl != null)
            {
                lineCtrl.PlayLinear(startPos, endPos);
            }
        }

        RaycastHit2D[] hits = Physics2D.RaycastAll(startPos, new Vector2(_facingDir, 0f), beamLength);
        for (int i = 0; i < hits.Length; i++)
        {
            SideViewEnemy2D enemy = hits[i].collider.GetComponent<SideViewEnemy2D>();
            if (enemy != null)
            {
                enemy.TakeDamage(GetScaledDamage(35));
            }
        }
    }

    // Skill 5: 버프 오라 + 지속 원형 Loop 쉴드 (I)
    private void OnBuffPerformed(InputAction.CallbackContext ctx)
    {
        if (Time.time < _nextBuffTime) return;
        _nextBuffTime = Time.time + buffCooldown;

        _isBuffActive = true;
        _buffEndTime = Time.time + 5.0f;

        if (_activeBuffInstance != null)
        {
            Destroy(_activeBuffInstance);
        }

        if (buffAuraVfxPrefab != null)
        {
            _activeBuffInstance = Instantiate(buffAuraVfxPrefab, transform);
            _activeBuffInstance.transform.localPosition = new Vector3(0f, -0.45f, 0f);
        }

        if (circularLoopRingVfxPrefab != null && _activeBuffInstance != null)
        {
            GameObject shieldRing = Instantiate(circularLoopRingVfxPrefab, _activeBuffInstance.transform);
            shieldRing.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            LineVfxController lineCtrl = shieldRing.GetComponent<LineVfxController>();
            if (lineCtrl != null)
            {
                lineCtrl.effectType = LineVfxController.EffectType.CircularLoopRing;
                lineCtrl.startRadius = 0.9f;
                lineCtrl.targetRadius = 0.9f;
                lineCtrl.isPersistentLoop = true;
                lineCtrl.PlayCircularLoop();
            }
        }
    }

    public void TakeDamage(int amount)
    {
        int finalDamage = _isBuffActive ? Mathf.Max(1, amount / 2) : amount;
        _currentHp = Mathf.Max(0, _currentHp - finalDamage);

        if (_sr != null)
        {
            _sr.color = new Color(1f, 0.3f, 0.3f, 1f);
            _hitFlashTimer = 0.12f;
        }

        if (playerHitVfxPrefab != null)
        {
            Instantiate(playerHitVfxPrefab, transform.position, Quaternion.identity);
        }

        if (_currentHp <= 0)
        {
            _currentHp = maxHp;
            transform.position = new Vector3(-5f, 0f, 0f);
        }
    }
}
