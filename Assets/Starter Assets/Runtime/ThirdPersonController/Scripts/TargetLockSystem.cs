using UnityEngine;
using Unity.Cinemachine;
using StarterAssets;


public class TargetLockSystem : MonoBehaviour
{
    [SerializeField] private Animator cameraAnimator; //drives the state-driven camera

    public CinemachineCamera unlockedCam; //freelook cam
    public CinemachineCamera lockedCam; //target lock cam
    public GameObject Enemy; //enemy we are locked onto

    [SerializeField] private float aimHeight = 1f; //to aim at chest instead of feet.

    public Vector3 AimPoint => Enemy.transform.position + Vector3.up * aimHeight; //world position that shots are aimed at.


    public void CamUnlocked() //leave target lock state
    {   
        cameraAnimator.SetBool("IsLocked", false);
    }

    public void CamLocked() //enter target lock state
    {
        cameraAnimator.SetBool("IsLocked", true);    


    }

    
}
