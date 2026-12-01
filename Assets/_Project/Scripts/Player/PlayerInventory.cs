using Fusion;
using UnityEngine;

public class PlayerInventory : NetworkBehaviour
{
    [Networked] public NetworkBool HasKey { get; set; }

    public void PickUpKey()
    {
        if (Object.HasStateAuthority)
        {
            HasKey = true;
            Debug.Log("Picked up a key!");
        }
    }

    public bool UseKey()
    {
        if (Object.HasStateAuthority && HasKey)
        {
            HasKey = false;
            Debug.Log("Consumed a key!");
            return true;
        }
        return false;
    }
}