using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Start : MonoBehaviour
{
    private GameObject _player;
    private InputPlayerComponent _playerComponent;
    [Inject]
    private void Construct(InputPlayerComponent playerComponent)
    {
        _player = playerComponent.gameObject;
    }



}
