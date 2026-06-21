using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DamageUtil
{
    public static Health GetHealth(GameObject obj)
    {
        if (obj == null) return null;

        // 1. direkt am Objekt
        Health hp = obj.GetComponent<Health>();
        if (hp != null) return hp;

        // 2. Parent
        hp = obj.GetComponentInParent<Health>();
        if (hp != null) return hp;

        // 3. Root (wichtig für Enemy Prefabs!)
        hp = obj.transform.root.GetComponent<Health>();
        if (hp != null) return hp;

        return null;
    }
}
