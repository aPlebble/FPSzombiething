using UnityEngine;

public class VendingMachineBehaviour : MonoBehaviour, IInteractable
{
    private Gun_Damage gunDamage;
    private GunFiring gunFire;
    private CoinsManager coinsManager;
    private PlayerMovement playerMovement;
    private UpgradeStatsManager upgradeStatsManager; // For updating UI
    public void Interact()
    {
        int value = (Random.Range(666, 669));
        if (coinsManager.coins >= 1000)
        {
            if (value == 666)
            {
                if (gunDamage.GunDamage >= 30)
                {
                    Debug.Log("MAXED OUT DAMAGE (30)");
                    coinsManager.SpendCoins(1000);
                }
                else
                {
                    upgradeStatsManager.AddDamage(2);
                    gunDamage.GunDamage += 2;
                    Debug.Log("+2 DAMAGE!");
                    coinsManager.SpendCoins(1000);
                }

            }
            if (value == 667)
            {
                if (playerMovement.walkSpeed == 10 && playerMovement.sprintSpeed == 15)
                {
                    Debug.Log("MAXED OUT SPEED");
                    coinsManager.SpendCoins(1000);
                }
                else
                {
                    playerMovement.walkSpeed += 1;
                    playerMovement.sprintSpeed  += 1;
                    upgradeStatsManager.AddWalkSpeed(2);
                    upgradeStatsManager.AddSprintSpeed(2);
                    Debug.Log("+1 SPEED!");
                    coinsManager.SpendCoins(1000);
                }

            }

            if (value == 668)
            {
                if (gunFire.FireCooldown <= 0.1)
                {
                    Debug.Log("MAXED OUT FIRERATE! (50)");
                    coinsManager.SpendCoins(1000);
                }
                else
                {
                    upgradeStatsManager.AddFirerate(5);
                    gunFire.FireCooldown -= 0.03f;
                    Debug.Log("+2 FIRERATE!");
                    coinsManager.SpendCoins(1000);
                }
            }

            // After any upgrade, update the UI stats
            upgradeStatsManager.UpdateUpgradeStatsUI();
        }
        else
        {
            Debug.Log("NOT ENOUGH COINS!");
        }

    }
    private void Start()
    {
        // Find the components in the scene
        gunDamage = FindAnyObjectByType<Gun_Damage>();
        gunFire = FindAnyObjectByType<GunFiring>();
        coinsManager = FindAnyObjectByType<CoinsManager>();
        playerMovement = FindAnyObjectByType<PlayerMovement>();

        // Find the UpgradeStats component to update the UI
        upgradeStatsManager = FindAnyObjectByType<UpgradeStatsManager>();
    }
}