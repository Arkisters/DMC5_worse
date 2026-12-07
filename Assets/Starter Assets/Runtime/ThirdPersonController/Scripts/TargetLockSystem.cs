using UnityEngine;
using Unity.Cinemachine;
using StarterAssets;


public class TargetLockSystem : MonoBehaviour
{
    public bool targetLocked;
    [SerializeField] ThirdPersonController playercontroller;
    //public Targetme Targetme;
    [SerializeField] private Animator cameraAnimator;

    public CinemachineCamera unlockedCam;
    public CinemachineCamera lockedCam;

    public Transform EnemyRoot;

    public GameObject Enemy;

    [SerializeField] private float aimHeight = 1f;

    public Vector3 AimPoint => Enemy.transform.position + Vector3.up * aimHeight;


    public void CamUnlocked()
    {   
        cameraAnimator.SetBool("IsLocked", false);
    }

    public void CamLocked()
    {
        cameraAnimator.SetBool("IsLocked", true);    


    }

    
}
