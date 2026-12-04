using UnityEngine;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using System;
using StarterAssets;


public class TargetLockSystem : MonoBehaviour
{
    public bool targetLocked;
    [SerializeField] ThirdPersonController playercontroller;
    //public Targetme Targetme;
    [SerializeField] private Animator cameraAnimator;

    public CinemachineCamera unlockedCam;
    public CinemachineCamera lockedCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      if (targetLocked != false)
        {
            targetLocked = false;
        }
    }

    // Update is called once per frame
    /*void Update()
    {
        if (targetLocked == true)
        {
             CamLocked();
        }
        else
        {
            CamUnlocked();
        }
    }*/

    public void CamUnlocked()
    {
        if (targetLocked == false)
        {
            cameraAnimator.SetBool("IsLocked", false);
        }
        
    }

    public void CamLocked()
    {
        if (targetLocked == true)
        {
            cameraAnimator.SetBool("IsLocked", false);
        }
    }

    
}
