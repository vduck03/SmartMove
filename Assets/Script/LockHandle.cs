using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockHandle : MonoBehaviour
{
    [SerializeField] private LockBlock[] lockBlock;

    public void Check()
    {
        Debug.Log($"{name}: LockHandler.Check() được gọi!");
        for (int i = 0; i < lockBlock.Length; i++)
        {
            if (lockBlock[i] != null)
            {
                Debug.Log($"{name}: Gọi lockBlock.Check() trên {lockBlock[i].name}");
                lockBlock[i].Check();
            }
            else
            {
                Debug.Log($"{name}: LockBlock là NULL!");
            }
        }
    }
}
