using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.Android.AndroidGame;

public class GunFiring : MonoBehaviour
{
    public ParticleSystem muzzleFlash; // Reference to the particle system for the muzzle flash
    public UnityEvent OnGunShoot;
    public float FireCooldown;
    public bool Automatic;
    private float CurrentCooldown;
    private Gun_Damage gunDamage;


    // Other variables like FireCooldown, Automatic, etc.

    void Start()
    {
        // Ensure the Gun_Damage script is attached to the same or a child object
        gunDamage = GetComponentInChildren<Gun_Damage>();

        if (gunDamage == null)
        {
            Debug.LogError("Gun_Damage script not found!");
        }
    }

    void Update()
    {
        if (Automatic)
        {
            if (Input.GetMouseButton(0) && CurrentCooldown <= 0f)
            {
                Shoot();
                CurrentCooldown = FireCooldown;
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0) && CurrentCooldown <= 0f)
            {
                Shoot();
                CurrentCooldown = FireCooldown;
            }
        }

        CurrentCooldown -= Time.deltaTime;
    }

    void Shoot()
    {
        Debug.Log("GunFiring.Shoot() called!");

        // Trigger the muzzle flash
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        // Call the Gun_Damage's Shoot method
        if (gunDamage != null)
        {
            gunDamage.Shoot();
        }
        else
        {
            Debug.LogError("Gun_Damage reference is null!");
        }
    }
}