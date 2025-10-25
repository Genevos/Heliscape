using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedestrianNavigation : MonoBehaviour
{
    [SerializeField] private float _stopDistance;

    private Vector3 _destination;
    private EnemyMovement _enemyMovement;
    public bool _bIsReachedDestination = false;
 
    private void Start()
    {
        _destination = transform.position;
        _enemyMovement = GetComponent<EnemyMovement>();
        _bIsReachedDestination = true;
    }

    public void SetDestination(Vector3 pointPosition, string pointName)
    {
        _destination = new Vector3(pointPosition.x, transform.position.y, pointPosition.z);
;        _bIsReachedDestination = false;
    }

    private void Update()
    {
        if (transform.position != _destination)
        {
            Vector3 destinationDirection = _destination - transform.position;
            destinationDirection.y = 0;

            float destinationDistance = destinationDirection.magnitude;

            if (destinationDistance >= _stopDistance)
            {
                _enemyMovement.Movement(destinationDistance, destinationDirection);
                _bIsReachedDestination = false;
            }
            else
            {
                _bIsReachedDestination = true;
            }
        }
        
    }


}
