using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;
    private PlayerInput _playerInput;
    private InputAction _aMove;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        _playerInput = GetComponent<PlayerInput>();
        _aMove = _playerInput.actions["Movement"];

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveVector = _aMove.ReadValue<Vector2>();
       
        
        if (moveVector.x > 0)
        {
            //me muevo para la derecha
            _animator.SetBool("TurnRight", true);
            _animator.SetBool("TurnLeft", false);
        }

        if (moveVector.x < 0)
        {
            //me muevo para izq
            _animator.SetBool("TurnRight", false);
            _animator.SetBool("TurnLeft", true);
        }

        if(moveVector.x == 0)
        {
            //Está quieto
            _animator.SetBool("TurnRight", false);
            _animator.SetBool("TurnLeft", false);
        }

     
    }
}
