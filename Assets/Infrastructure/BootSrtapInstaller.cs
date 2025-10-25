using Cinemachine;
using UnityEngine;
using Zenject;
using Zenject.SpaceFighter;
public class BootSrtapInstaller : MonoInstaller
{
    public Transform StartPoint;
    public GameObject PrefabPlayer;
    public CinemachineVirtualCamera PrefabCameraNormal;
    public CinemachineVirtualCamera PrefabCameraAim;
    
    public override void InstallBindings()
    {
        BindPLayer();
        BindCameraNormal();
        BindCameraAim();
    }

    private void BindPLayer()
    {
        InputPlayerComponent PLayerController = Container
            .InstantiatePrefabForComponent<InputPlayerComponent>(PrefabPlayer, StartPoint.position,
            Quaternion.identity, null);
        Container
            .Bind<InputPlayerComponent>()
            .FromInstance(PLayerController)
            .AsSingle();
    }
    private void BindCameraNormal()
    {

        CinemachineInputProvider cameraNormal  = Container
            .InstantiatePrefabForComponent<CinemachineInputProvider>(PrefabCameraNormal, StartPoint.position,
            Quaternion.identity, null);
        Container
            .Bind<CinemachineInputProvider>()
            .FromInstance(cameraNormal)
            .AsSingle();
           
    }

    private void BindCameraAim()
    {
        CinemachineVirtualCamera cameraAim = Container
            .InstantiatePrefabForComponent<CinemachineVirtualCamera>(PrefabCameraAim, StartPoint.position,
            Quaternion.identity, null);
        Container
            .Bind<CinemachineVirtualCamera>()
            .FromInstance(cameraAim)
            .AsSingle();
    }
}
