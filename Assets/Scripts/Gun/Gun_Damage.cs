using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Gun_Damage : MonoBehaviour
{
    public float GunDamage;
    public float BulletRange;
    private Transform playerCamera;
    public ParticleSystem muzzleFlash; // Reference to the particle system for the muzzle flash
    private void Start()
    {
        playerCamera = Camera.main.transform;
    }
    public void Shoot()
    {
        Debug.Log("Shoot event triggered");
        Ray gunray = new Ray(playerCamera.position, playerCamera.forward);
        if (Physics.Raycast(gunray, out RaycastHit hitInfo, BulletRange))
        {
            Debug.Log($"Raycast hit: {hitInfo.collider.gameObject.name}");
            if (hitInfo.collider.gameObject.TryGetComponent(out Entity enemy))
            // Gets a class then a component that is the type of entity on an object accessed via a Raycast
            {
                Debug.Log("Hit an enemy!");
                enemy.Health -= GunDamage;
                // Subtracts Health via the damage variable
            }
            else
            {
                Debug.Log("Hit something other than an enemy.");
            }
        }
        else
        {
            Debug.Log("Raycast did not hit anything.");
        }
    }
}
