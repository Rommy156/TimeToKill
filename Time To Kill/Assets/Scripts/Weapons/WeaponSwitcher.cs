using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private BaseWeapon[] weapons;
    [SerializeField] private GameObject[] weaponModels;
    [SerializeField] private int startingWeaponIndex = 0;
    private int currentWeaponIndex = -1;
    private void Start()
    {
        SwitchWeapon(startingWeaponIndex);
    }
    private void Update()
    {
        if (Keyboard.current == null)
            return;
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            int nextWeaponIndex= (currentWeaponIndex+1)% weapons.Length;
            SwitchWeapon(nextWeaponIndex);
        }
       
    
    }
    private void SwitchWeapon(int index)
    {
        if (weapons == null || weaponModels == null)
            return;
        if (index < 0 ||
            index >= weapons.Length ||
            index >= weaponModels.Length)
            return;

        if (weapons[index] == null || weaponModels[index] == null)
        {
            Debug.LogWarning("weapon is missing at index" + index, this);
            return;
        }
        //disable previous weapon
        if (currentWeaponIndex >= 0)
        {
            if (weapons[currentWeaponIndex] != null)
                weapons[currentWeaponIndex].enabled = false;
            if (weaponModels[currentWeaponIndex] != null)
                weaponModels[currentWeaponIndex].SetActive(false);
        }
        //enable selected weapon -show model
        weapons[index].enabled = true;
        weaponModels[index].SetActive(true);
        currentWeaponIndex = index;
        Debug.Log("Selected weapon:" + weapons[index].GetType().Name);
    }
}
