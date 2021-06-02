using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickableCoinItem : PickableItem
{
    [SerializeField] private int m_Amount = 5;

    public override void Pickup()
    {
        Destroy(gameObject);
    }
}
