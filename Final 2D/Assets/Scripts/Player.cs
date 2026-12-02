using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;

    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 

    private void Update()
    {
        // left/right movement + animation
        _rigidbody.linearVelocity = new Vector2(
            Input.GetAxis("Horizontal") * _speed, 
            _rigidbody.linearVelocity.y);

        if(_rigidbody.linearVelocity.x != 0.0f)
        {
            _animator.SetBool("walking", true);
        }
        else
        {
            _animator.SetBool("walking", false);
        }


        //jump movement + animation
        if (Input.GetKey(KeyCode.W) && _isGrounded || Input.GetKey(KeyCode.UpArrow) && _isGrounded)
        {
            _isGrounded = false;
            _rigidbody.linearVelocity = new Vector2(
                _rigidbody.linearVelocity.x, 
                _jump);

            if (_rigidbody.linearVelocity.y != 0.0f && _isGrounded == false)
            {
                _animator.SetTrigger("jump");
            }
          
        }


        //kick
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }


        //character facing
        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (Input.GetAxis("Horizontal") > 0 && _facingLeft)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }

    }

    // ------------------------------------------------------------------------
    private void Kick()
    { 
            // Set animation parameter.
            _animator.SetTrigger("kick");

            // Either activate left or right kick based on character facing

            if (_facingLeft == true)
            {
                _kickLeft.SetActive(true);
            }
            else
            {
                _kickRight.SetActive(true);
            }

    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("Ground") || collision.gameObject.tag.Equals("Platform"))
        {
            _isGrounded = true;
        }
    }

}
