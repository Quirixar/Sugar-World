using System.Transactions;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class PlayerController : MonoBehaviour


{
    [Header("Health")]
    public int maxHealth = 10;
    public int health { get { return currentHealth; } }
    int currentHealth;

    [Header("Health")]
    public float speed = 3.0f;
    Rigidbody2D rb2d;

    [Header("Invencibility")]
    public float invencibleT = 2.0f;
    bool isinvencible;
    float isinvencibletimer;

    [Header("Components")]
    Animator animator;
    AudioSource audioSource;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public AudioClip shoot;

    private Vector2 moveInput;
    private Vector2 lookDirection = new Vector2(1, 0);

    InputSystem_Actions inputActions;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }


    void OnEnable()
    {
        inputActions.Player.Enable();

       // inputActions.Player.shoot.performed += OnFire;
    }

    void OnDisable()
    {
       // inputActions.Player.shoot.performed -= OnFire;

        inputActions.Player.Disable();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        if (!Mathf.Approximately(moveInput.x, 0.0f) || !Mathf.Approximately(moveInput.y, 0.0f))
        {
            lookDirection.Set(moveInput.x, moveInput.y);
            lookDirection.Normalize();
        }

        animator.SetFloat("LookX", lookDirection.x);
        animator.SetFloat("LookY", lookDirection.y);
        animator.SetFloat("Speed", moveInput.magnitude);

        if (isinvencible)
        {
            isinvencibletimer -= Time.deltaTime;
            if (isinvencibletimer < 0)
                isinvencible = false;
        }
    }


    void FixedUpdate()
    {
        Vector2 position = rb2d.position;
        position = position + moveInput * speed * Time.fixedDeltaTime;
        rb2d.MovePosition(position);
    }


   /* void OnFire(InputAction.CallbackContext context)
    {
        Launch();
        audioSource.PlayOneShot(shoot);
    }*/


    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isinvencible)
                return;

            isinvencible = true;
            isinvencibletimer = invencibleT;
    }

        animator.SetTrigger("Hit");
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
      //  LifeBar.instance.SetValue(currentHealth / (float)maxHealth);
    }


  /*  void Launch()
    {
        GameObject bulletObject = Instantiate(bulletPrefab, rb2d.position + Vector2.up * 0.5f, Quaternion.identity);
        Bullet bullet = bulletObject.GetComponent<Bullet>();

        if (bullet != null)
        {
            bullet.Launch(lookDirection, 300);
        }

        else
        {
            Debug.LogError("El prefab no tiene el component Bullet asignado.");
        }

        animator.SetTrigger("Launch");

    } */

    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }


}