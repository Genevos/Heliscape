using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyMovement : MonoBehaviour

{
    [SerializeField] private float enemySpeed = 3.0f;
    [SerializeField] private float _rotationSpeed = 2f;
    [SerializeField] private float gravityValue = -9.81f;
    private Vector3 enemyVelocity;

    private CharacterController _characterController;
    public bool _bIsReachedDestination = false;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void Movement(float destination, Vector3 destinationDirection)
    {
        if (_characterController.isGrounded && enemyVelocity.y < 0)
        {
            enemyVelocity.y = -2f;    
        }

        Quaternion targetRotation = Quaternion.LookRotation(destinationDirection);
        transform.rotation = Quaternion.RotateTowards
            (
            transform.rotation,
            targetRotation,
            _rotationSpeed * Time.deltaTime
            );
        
        _characterController.Move(destinationDirection.normalized * enemySpeed * Time.deltaTime);
        enemyVelocity.y += gravityValue * Time.deltaTime;
        _characterController.Move(enemyVelocity * Time.deltaTime);
 
    }
}


