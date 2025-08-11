using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LockBlock : MonoBehaviour
{
    [SerializeField] private GameObject BlockLocked;
    [SerializeField] private TextMeshProUGUI LockCount;
    [SerializeField] private int numberCheck = 5;

    private void Awake()
    {
        BlockLocked.SetActive(false);
    }

    private void Update()
    {
        LockCount.text = numberCheck.ToString();
    }

    public void Check()
    {
        numberCheck--;
        if(numberCheck == 0)
        {
            Destroy(gameObject);
            BlockLocked.SetActive(true);
        }
    }
}
