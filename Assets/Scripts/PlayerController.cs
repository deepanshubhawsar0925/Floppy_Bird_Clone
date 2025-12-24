using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public SoundManager SM;

    public float speed = 5;
    public bool isDead = false;

    Rigidbody2D playerRb;
    private Collider2D collider_2D;
    private Animator animator;

    public GameObject gameOverScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        collider_2D = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && isDead == false)
        {
            SM.Play_Flop();
            playerRb.linearVelocity = Vector2.up * speed;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        SM.Play_Hit();
        isDead = true;
        animator.Play("Die");
        collider_2D.enabled = false;
        playerRb.linearVelocity = Vector2.up * speed;
        gameOverScreen.SetActive(true);
    }
}
