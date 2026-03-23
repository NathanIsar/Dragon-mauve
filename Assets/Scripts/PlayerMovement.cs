using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 _move;
    [SerializeField] private Camera _camera;

    [SerializeField] private Animator _animator;
    [SerializeField] private Rigidbody _rigidbody;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float flySpeed = 5f;
    [SerializeField] private float jumpForce = 1000f;
    [SerializeField] private float maxmoveSpeed = 10f;
    [SerializeField] private float jumpcooldown = 0.5f;
    [SerializeField] private float flyUpwardForce = 5f;
    private float _lastJumpTime;
    [SerializeField] private bool didjump = false;

    [Header("State Booleans")]
    private bool isFlying = false;
    private bool isWalking = false;
    private bool isAttacking = false;
    private bool isAttackingStrong = false;
    private bool isCharging = false;
    private bool isHoldingLightning = false;

    [Header("Sound")]
    [SerializeField] private AudioClip FireballSound;
    [SerializeField] private AudioClip MegaFireballSound;
    [SerializeField] private AudioClip LightningSound;
    [SerializeField] private AudioClip MegaLightningSound;
    [SerializeField] private AudioClip ChargingSound;



    public bool IsCharging { get => isCharging; set => isCharging = value; }

    public enum ElementType
    {
        Fire,
        Ice,
        Earth,
        Lightning
    }
    [SerializeField] private ElementType currentElement = ElementType.Fire;

    [Header("Ground Check")]
    [SerializeField] bool grounded;
    [SerializeField] float groundCheckDistance = 0.2f;
    [SerializeField] LayerMask groundMask;
    [SerializeField] Transform groundCheck; //point sous le joueur

    private GameObject currentTarget;
    private GameObject activeLightningEffect;

    [Header("Fireball Settings")]
    [SerializeField] private GameObject megaBoomPrefab;
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private Transform fireballSpawnPoint;
    [SerializeField] private float fireballSpeed = 20f;
    [SerializeField] private float fireballCooldown = 0.5f;
    private float _lastFireballTime;

    [Header("Lightning Settings")]
    [SerializeField] private GameObject LightningPrefab;
    [SerializeField] private GameObject lightningMegaPrefab;

    [Header("Ice Settings")]
    [SerializeField] private GameObject IceProjectilePrefab;
    [SerializeField] private GameObject IceMegaPrefab;

    [Header("Earth Settings")]
    [SerializeField] private GameObject earthProjectilePrefab;
    [SerializeField] private GameObject earthMegaPrefab;

    [Header("Input Action References")]
    [SerializeField] InputActionReference _MoveInput;
    [SerializeField] private InputActionReference _JumpInput;
    [SerializeField] private InputActionReference _InteractInput;
    [SerializeField] private InputActionReference _ChargeInput;
    [SerializeField] private InputActionReference _ElementChangeInput;
    [SerializeField] private InputActionReference _FireElementInput;
    [SerializeField] private InputActionReference _IceElementInput;
    [SerializeField] private InputActionReference _EarthElementInput;
    [SerializeField] private InputActionReference _LightningElementInput;
    [SerializeField] private InputActionReference _FlyingInput;
    [SerializeField] private InputActionReference _SimpleAttackInput;
    [SerializeField] private InputActionReference _ChargedAttackInput;

    private void Start()
    {
        //Movement
        _MoveInput.action.Enable();
        _MoveInput.action.performed += OnMove;
        _MoveInput.action.canceled += OnMove;

        //Jump
        _JumpInput.action.Enable();
        _JumpInput.action.started += OnJumpStarted;
        _JumpInput.action.canceled += OnJumpCanceled;

        //Simple Attack
        _SimpleAttackInput.action.Enable();
        _SimpleAttackInput.action.started += OnSimpleAttackStarted;
        _SimpleAttackInput.action.canceled += OnSimpleAttackCanceled;

        //Charged Attack
        _ChargedAttackInput.action.Enable();
        _ChargedAttackInput.action.performed += OnChargedAttack;

        //Charging
        _ChargeInput.action.Enable();
        _ChargeInput.action.started += OnChargeStarted;
        _ChargeInput.action.canceled += OnChargeCanceled;

        _FireElementInput.action.Enable();
        _FireElementInput.action.performed += ctx => SetElement(ElementType.Fire);

        _LightningElementInput.action.Enable();
        _LightningElementInput.action.performed += ctx => SetElement(ElementType.Lightning);

        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnDestroy()
    {
        // Movement
        _MoveInput.action.performed -= OnMove;
        _MoveInput.action.canceled -= OnMove;

        // Jump
        _JumpInput.action.started -= OnJumpStarted;
        _JumpInput.action.canceled -= OnJumpCanceled;

        // Simple Attack
        _SimpleAttackInput.action.started -= OnSimpleAttackStarted;
        _SimpleAttackInput.action.canceled -= OnSimpleAttackCanceled;

        // Charged Attack
        _ChargedAttackInput.action.performed -= OnChargedAttack;

        // Charging
        _ChargeInput.action.started -= OnChargeStarted;
        _ChargeInput.action.canceled -= OnChargeCanceled;


        _FireElementInput.action.performed -= ctx => SetElement(ElementType.Fire);
        _LightningElementInput.action.performed -= ctx => SetElement(ElementType.Lightning);
    }

    void OnMove(InputAction.CallbackContext context)
    {
        _move = context.ReadValue<Vector2>();
    }

    void OnJumpStarted(InputAction.CallbackContext context)
    {
        //Saut initial si au sol
        if (grounded && Time.time >= _lastJumpTime + jumpcooldown)
        {
            Jump();
            _lastJumpTime = Time.time;
        }
        //Si on maintient et qu'on est en l'air, on active le vol
        else if (!grounded)
        {
            isFlying = true;
            if (_rigidbody != null)
            {
                _rigidbody.constraints = RigidbodyConstraints.FreezePositionY;
                _rigidbody.constraints |= RigidbodyConstraints.FreezeRotation;  
            }
        }
    }

    void OnJumpCanceled(InputAction.CallbackContext context)
    {
        //Dès qu'on relâche, on désactive le vol
        _animator.SetBool("Jump", false);
        didjump = false;
        if (isFlying)
        {
            isFlying = false;
            _rigidbody.constraints = RigidbodyConstraints.None;
            if (_rigidbody != null)
            {
                _rigidbody.useGravity = true;
            }
        }
    }

    private void OnElementChanged()
    {
        switch (currentElement)
        {
            case ElementType.Fire:
                Debug.Log("Mode Feu activé");
                break;
            case ElementType.Ice:
                Debug.Log("Mode Ice activé");
                break;
            case ElementType.Earth:
                Debug.Log("Mode Terre activé");
                break;
            case ElementType.Lightning:
                Debug.Log("Mode Foudre activé");
                break;
        }

    }
    private void PerformSimpleAttack()
    {
        switch (currentElement)
        {
            case ElementType.Fire:
                ShootFireball();
                Invoke(nameof(ResetAttack), 0.5f);
                break;
            case ElementType.Ice:
                //ShootIceProjectile();
                break;
            case ElementType.Earth:
                //ShootEarthProjectile();
                break;
            case ElementType.Lightning:
                //ShootLightning();
                StartLightning();
                break;
        }
    }

    private void PerformChargedAttack()
    {
        switch (currentElement)
        {
            case ElementType.Fire:
                ShootMegaBoom();
                break;
            case ElementType.Ice:
                //ShootMegaIce();
                break;
            case ElementType.Earth:
                //ShootMegaEarth();
                break;
            case ElementType.Lightning:
                ShootMegaLightning();
                break;
        }
    }

    void OnSimpleAttackStarted(InputAction.CallbackContext context)
    {
        if (!isAttacking && !isAttackingStrong)
        {
            isAttacking = true;
            PerformSimpleAttack();
           
        }
    }
    void OnSimpleAttackCanceled(InputAction.CallbackContext context)
    {
        if(isHoldingLightning)
        {
           StopLightning(); 
        }
        if(!isAttacking && !isAttackingStrong) 
        {
            ResetAttack();
        }
    }

    void OnChargedAttack(InputAction.CallbackContext context)
    {
        if (!isAttacking && !isAttackingStrong)
        {
            isAttackingStrong = true;
            PerformChargedAttack();
            Invoke(nameof(ResetStrongAttack), 1f);
        }
    }

    void OnChargeStarted(InputAction.CallbackContext context)
    {
        isCharging = true;
        SoundManager.Instance.PlayLoopSound(ChargingSound, 0.3f, 1);
    }

    void OnChargeCanceled(InputAction.CallbackContext context)
    {
        isCharging = false;
        SoundManager.Instance.StopLoopSound(true, 1);
    }

    private void ResetAttack()
    {
        isAttacking = false;
    }

    private void ResetStrongAttack()
    {
        isAttackingStrong = false;
    }

    public void Update()
    {
        CheckGrounded();
        HandleAnimation();
        Move(_move);

        if (isFlying && _rigidbody != null)
        {
            Vector3 velocity = _rigidbody.linearVelocity;
            velocity.y = flyUpwardForce;
            _rigidbody.linearVelocity = velocity;
        }

        if (isHoldingLightning && activeLightningEffect != null)
        {
            UpdateLightningPosition();
        }
    }

    private void CheckGrounded()
    {
        if (!didjump && !isFlying)
        {
            grounded = Physics.CheckSphere(groundCheck.position, groundCheckDistance, groundMask);
        }
    }

    private void HandleAnimation()
    {
        _animator.SetBool("Walking", _move != Vector2.zero);
        _animator.SetBool("Grounded", grounded);
        _animator.SetBool("Attacking", isAttacking);
        _animator.SetBool("AttackingStrong", isAttackingStrong);
        _animator.SetBool("Charging", isCharging);
        _animator.SetBool("Flying", isFlying);
    }

    private void Jump()
    {
        _animator.SetBool("Jump", true);

        if (_rigidbody != null)
        {
            _rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            Vector3 velocity = _rigidbody.linearVelocity;
            velocity.y = 0;
            _rigidbody.linearVelocity = velocity;
            grounded = false;
            didjump = true;
        }
    }

    private void ShootFireball()
    {
        SoundManager.Instance.PlaySFX(FireballSound, 0.3f);
        if (fireballPrefab == null)
        {
            Debug.LogWarning("Fireball Prefab n'est pas assigné!");
            return;
        }

        Vector3 basePos = fireballSpawnPoint.position;
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        float spreadAngle = 15f;
        float lateralOffset = 0.5f;
        float forwardOffset = 0.1f;

        Vector3 spawnBase = basePos + forward * forwardOffset;
        //GAUCHE 
        Vector3 leftPos = spawnBase - right * lateralOffset;
        Vector3 leftDir = Quaternion.Euler(0, -spreadAngle, 0) * forward;
        CreateFireball(fireballPrefab, leftPos, leftDir);

        //CENTRE
        CreateFireball(fireballPrefab, spawnBase, forward);

        //DROITE
        Vector3 rightPos = spawnBase + right * lateralOffset;
        Vector3 rightDir = Quaternion.Euler(0, spreadAngle, 0) * forward;
        CreateFireball(fireballPrefab, rightPos, rightDir);

        isAttacking = true;
        Invoke(nameof(ResetAttack), 0.3f);
    }

    private void ShootMegaBoom()
    {
        if (megaBoomPrefab == null)
        {
            Debug.LogWarning("Fireball Prefab n'est pas assigné!");
            return;
        }

        Vector3 basePos = fireballSpawnPoint.position;
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 spawnBase = basePos + forward;
        SoundManager.Instance.PlaySFX(MegaFireballSound, 0.3f);
        CreateFireball(megaBoomPrefab, spawnBase, forward);
    }

    private void CreateFireball(GameObject prefab, Vector3 position, Vector3 direction)
    {
        GameObject fireball = Instantiate(prefab, position, Quaternion.LookRotation(direction));

        Rigidbody rb = fireball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = direction.normalized * fireballSpeed;
        }

        Destroy(fireball, 2f);
    }

    private void StartLightning()
    {
        if (LightningPrefab == null)
        {
            Debug.LogWarning("Lightning Prefab n'est pas assigné!");
            return;
        }

        isHoldingLightning = true;

        Vector3 origin = fireballSpawnPoint.position;
        Vector3 direction = transform.forward;

        activeLightningEffect = Instantiate(LightningPrefab, origin, Quaternion.LookRotation(direction));
     
        PerformLightningRaycast();
        SoundManager.Instance.PlayLoopSound(LightningSound, 0.3f, 1);
    }

    private void PerformLightningRaycast()
    {
        Vector3 origin = fireballSpawnPoint.position;
        Vector3 direction = transform.forward;

        Debug.DrawRay(origin, direction * 100f, Color.cyan, 0.1f);

        RaycastHit hit;
        if (Physics.Raycast(origin, direction, out hit, 100f))
        {
            if (hit.collider.CompareTag("ElecWeak"))
            {
                Debug.Log($"La foudre touche : {hit.collider.name}");
                currentTarget = hit.collider.gameObject;

            }
        }
        else
        {
            currentTarget = null;
        }
    }

    private void UpdateLightningPosition()
    {
        Vector3 origin = fireballSpawnPoint.position;
        Vector3 direction = transform.forward;

        activeLightningEffect.transform.position = origin;
        activeLightningEffect.transform.rotation = Quaternion.LookRotation(direction);

        PerformLightningRaycast();
    }

    private void StopLightning()
    {
        isHoldingLightning = false;

        if (activeLightningEffect != null)
        {
            Destroy(activeLightningEffect);
            activeLightningEffect = null;
        }
       
        currentTarget = null;
        ResetAttack();
        SoundManager.Instance.StopLoopSound(true, 1);
    }

    private void ShootMegaLightning()
    {
        if (lightningMegaPrefab == null)
        {
            Debug.LogWarning("Ligtning Prefab n'est pas assigné!");
            return;
        }

        Vector3 basePos = fireballSpawnPoint.position;
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 spawnBase = basePos + forward;

        SoundManager.Instance.PlaySFX(MegaLightningSound, 0.3f);
        CreateFireball(lightningMegaPrefab, spawnBase, forward);
    }

    private void Move(Vector2 input)
    {
        if (input.sqrMagnitude < 0.01f)
            return;

        float currentSpeed = isFlying ? flySpeed : moveSpeed;
        float scaledSpeed = currentSpeed * Time.deltaTime;

        Vector3 moveDir;

        if (_camera != null)
        {
            Vector3 camForward = _camera.transform.forward;
            Vector3 camRight = _camera.transform.right;

            camForward.y = 0;
            camRight.y = 0;

            camForward.Normalize();
            camRight.Normalize();

            // THIS is the correct, rotation-proof mapping
            moveDir = camForward * input.y + camRight * input.x;
        }
        else
        {
            moveDir = new Vector3(input.x, 0, input.y);
        }

        transform.Translate(moveDir * scaledSpeed, Space.World);

        if (moveDir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(moveDir);
    }


    public void SetElement(ElementType element)
    {
        currentElement = element;
        OnElementChanged();
    }

    public ElementType GetCurrentElement()
    {
        return currentElement;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = grounded ? Color.green : Color.red;
        // Visualise le point de spawn de la boule de feu
        if (fireballSpawnPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(fireballSpawnPoint.position, 0.2f);
        }
    }
}