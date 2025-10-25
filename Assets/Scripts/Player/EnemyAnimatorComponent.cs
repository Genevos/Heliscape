using UnityEngine;

public class EnemyAnimatorComponent : MonoBehaviour
{
    internal Animator _animator;
    internal int _moveXAnimParameterID;
    internal int _moveZAnimParameterID;
    private EnemyMovement enemyMovement;
    private PedestrianNavigation _pedestrianNavigation;

    private void Start()
    {
        _pedestrianNavigation = GetComponent<PedestrianNavigation>();
        enemyMovement = GetComponent<EnemyMovement>();
        _animator = GetComponent<Animator>();
        //_animator.SetFloat("MoveX", 1.0f);
        _moveXAnimParameterID = Animator.StringToHash("bIsMove");
       // Debug.Log($"{_animator}");
    }

    private void Update()
    {
        _animator.SetBool(_moveXAnimParameterID, _pedestrianNavigation._bIsReachedDestination);
        //_animator.SetFloat(_moveZAnimParameterID, enemyMovement.enemyVelocity.y);
    }
}
