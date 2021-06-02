using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public event Action OnLavaCollision = null;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<LavaObject>(out var lava))
        {
            OnLavaCollision?.Invoke();
        }
        else if (collision.TryGetComponent<PickableItem>(out var pickable))
        {
            pickable.Pickup();
        }
    }
}
