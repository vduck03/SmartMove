using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject[] blocks;
    [SerializeField] private int touchMax = 20;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject winScreen;

    private int blockCount;
     
    public static GameManager instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        blockCount = blocks.Length;
        gameOverScreen.SetActive(false);
        winScreen.SetActive(false);
    }

    public bool CanTouch()
    {
        return touchMax > 0;
    }

    public void CountTouchTime()
    {
        touchMax--;
        GameOver();
    }

    public void BlockDestroyed()
    {
        blockCount --;
        GameOver();
    }

    private void GameOver()
    {
        if (touchMax <= 0)
        {
            gameOverScreen.SetActive(true);
        }else if (blockCount <= 0)
        {
            winScreen.SetActive(true);
        }
    }

    public int GetTouchCount()
    {
        return touchMax;
    }
}
