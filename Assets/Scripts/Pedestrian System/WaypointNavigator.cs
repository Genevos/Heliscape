using UnityEngine;
using Random = UnityEngine.Random;

public class WaypointNavigator : MonoBehaviour
{
    public Waypoint _currentWaypoint;

    private PedestrianNavigation _characterController;
    private int _direction;

    private void Awake()
    {
        if (!_characterController)
        {
            _characterController = GetComponent<PedestrianNavigation>();
        }
    }

    private void Start()
    {
        _direction = Mathf.RoundToInt(Random.Range(0f, 1f));
        _characterController.SetDestination(_currentWaypoint.GetPosition(), _currentWaypoint.name);
    }

    private void Update()
    {
        if (_characterController._bIsReachedDestination)
        {
            bool bIsShouldBranch = false;

            if (_currentWaypoint.branches != null && _currentWaypoint.branches.Count > 0)
            {
                bIsShouldBranch = Random.Range(0f, 1f) <= _currentWaypoint.branchesRatio ? true : false;
            }

            if (bIsShouldBranch)
            {
                _currentWaypoint = _currentWaypoint.branches[Random.Range(0, _currentWaypoint.branches.Count - 1)];
            }
            else
            {
                if (_direction == 0)
                {
                    if (_currentWaypoint.nextWaypoint != null)
                    {
                        _currentWaypoint = _currentWaypoint.nextWaypoint;
                    }
                    else
                    {
                        _currentWaypoint = _currentWaypoint.previousWaypoint;
                        _direction = 1;
                    }
                }
                else if (_direction == 1)
                {
                    if (_currentWaypoint.previousWaypoint != null)
                    {
                        _currentWaypoint = _currentWaypoint.previousWaypoint;
                    }
                    else
                    {
                        _currentWaypoint = _currentWaypoint.nextWaypoint;
                        _direction = 0;
                    }
                }
            }

            _characterController.SetDestination(_currentWaypoint.GetPosition(), _currentWaypoint.name);
        }
    }
}
