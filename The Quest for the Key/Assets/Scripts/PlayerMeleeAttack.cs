using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.CorgiEngine;
using MoreMountains.Tools;
using System.Diagnostics;

public class PlayerMeleeAttack : MonoBehaviour
{
    private CharacterHandleWeapon _handleWeapon;
    private Weapon _currentWeapon;
    private WeaponAim _weaponAim;
    private MeleeWeapon _meleeWeapon;

    private CorgiController _corgiController;


    void Awake()
    {
        _handleWeapon = GetComponentInParent<Character>()?.FindAbility<CharacterHandleWeapon>();

        // Get CorgiController from the parent
        _corgiController = GetComponentInParent<CorgiController>();

    }

    public void StartMeleeAttack()
    {
        // Block inputs
        if (_corgiController != null)
        {

        }
    }

    public void EndMeleeAttack()
    {
        // Unlock inputs
        if (_corgiController != null)
        {

        }
    }
}
