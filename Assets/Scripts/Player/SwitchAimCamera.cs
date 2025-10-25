using Cinemachine;
using System;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;


public class SwitchAimCamera : MonoBehaviour, ICanavas
{
    [SerializeField] private int priorityAimCamera = 9;
    [SerializeField] private CanvasType type;

    [SerializeField] private Canvas canvasAim;
    private CinemachineVirtualCamera aimCamera;




    private void Awake()
    {
        aimCamera = GetComponent<CinemachineVirtualCamera>();
        Debug.Log(canvasAim);
    }

    public void AimCameraEnabled()
    {
        aimCamera.Priority += priorityAimCamera;
        Debug.Log($"{aimCamera.Priority}");
    }
    public void AimCameraDisabled()
    {
        aimCamera.Priority -= priorityAimCamera;
    }

    public void Show() => canvasAim.enabled = true;
    public void Hide() => canvasAim.enabled = false;

    public CanvasType Type => type;
}
