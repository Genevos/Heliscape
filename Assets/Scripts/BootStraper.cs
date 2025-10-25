using UnityEngine;
using Zenject;

public class BootStraper : MonoInstaller
{

    [SerializeField] private InputPlayerComponent _inputPlayerComponent;
    [SerializeField] private GameObject playerPrefab;
    public override void InstallBindings()
    {
        var player = Container.InstantiatePrefabForComponent<InputPlayerComponent>(playerPrefab);
        Container.Bind<InputPlayerComponent>().AsSingle().NonLazy();
        DontDestroyOnLoad(player.gameObject);
    }
}