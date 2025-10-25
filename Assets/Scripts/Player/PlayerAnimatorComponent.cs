using UnityEngine;

public class PlayerAnimatorComponent : MonoBehaviour
{
    internal Animator _animator;
    internal int _moveXAnimParameterID;
    internal int _moveZAnimParameterID;

    [SerializeField] internal float animationSmoothTime = 0.2f;
    internal Vector2 currentAnimationBlendVector;
    internal Vector2 animationVelocity;
  

    private void Start()
    {
        _animator = GetComponent<Animator>();
        //_animator.SetFloat("MoveX", 1.0f);
        _moveXAnimParameterID = Animator.StringToHash("MoveX");
        _moveZAnimParameterID = Animator.StringToHash("MoveZ");

    }

    public void MoveAnimation(Vector2 input)
    {
        _animator.SetFloat(_moveXAnimParameterID, currentAnimationBlendVector.x);
        _animator.SetFloat(_moveZAnimParameterID, currentAnimationBlendVector.y);
    }

    private void Update()
    {
        
    }
}
