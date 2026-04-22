using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip flySound;
    public AudioClip hitSound;
    public AudioClip dieSound;
    public AudioClip scoreSound;

    private SpriteRenderer spriteRenderer;

    public Sprite[] sprites;

    private int spriteIndex;

    private Vector3 direction;

    public float gravity = -9.8f;

    public float strength = 5f;

    
    private bool isDead = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        direction = Vector3.zero;
        
        isDead = false; 
    }

    private void Update()
    {
        
        if (!isDead)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                direction = Vector3.up * strength;
                audioSource.PlayOneShot(flySound);
            }

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    direction = Vector3.up * strength;
                    audioSource.PlayOneShot(flySound);
                }
            }
        }

        
        float dt = isDead ? Time.unscaledDeltaTime : Time.deltaTime;
        
        direction.y += gravity * dt;
        transform.position += direction * dt;
    }

    private void AnimateSprite()
    {
        spriteIndex++;

        if (spriteIndex >= sprites.Length)
        {
            spriteIndex = 0;
        }

        spriteRenderer.sprite = sprites[spriteIndex];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return; 

        if (other.CompareTag("Obstacle"))
        {
            isDead = true; 

            audioSource.PlayOneShot(hitSound);
            audioSource.PlayOneShot(dieSound);

            direction = Vector3.down * 5f; 

            FindObjectOfType<GameManager>().GameOver();
        }
        else if (other.CompareTag("Scoring"))
        {
            audioSource.PlayOneShot(scoreSound);
            FindObjectOfType<GameManager>().IncreaseScore();
        }
    }
}