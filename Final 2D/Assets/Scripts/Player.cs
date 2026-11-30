using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Rigidbody2D _body;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Animator _animator;

    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;
    private float _moveInput;
    private bool _jumprequest;


    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 

    // ------------------------------------------------------------------------

    private void Update()
    {
        _moveInput = Input.GetAxisRaw("Horizontal");

        if (_moveInput != 0f)
        {
            _facingLeft = _moveInput < 0f;
            _spriteRenderer.flipX = _facingLeft;
        }

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            _jumprequest = true;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }
        _animator.SetBool("IsWalking", _moveInput != 0f);
        _animator.SetBool("IsGrounded", _isGrounded);
    }

    private void FixedUpdate()
    {
        Vector2 velocity = _body.linearVelocity;
        velocity.x = _moveInput * _speed;

        if (_jumprequest && _isGrounded)
        {
            velocity.y = _jump;
            _isGrounded = false;
        }

        _jumprequest = false;
        _body.linearVelocity = velocity;
    }
    private void Kick()
    {
        // Set animation parameter.

        // Either activate left or right kick based on character facing
        _animator.SetTrigger("Kick");
        GameObject hitbox;

        if (_facingLeft)
        {
            hitbox = _kickLeft;
        }
        else
        {
            hitbox = _kickRight;
        }

        if (hitbox != null)
        {
            hitbox.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGroundContact(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckGroundContact(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }

    private void CheckGroundContact(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
        {
            return;
        }

        _isGrounded = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                _isGrounded = true;
                break;
            }
        }
    }
}
