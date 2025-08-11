using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private AudioClip moveSound;
    [SerializeField] private AudioClip varSound;
    
    private AudioSource audioSource;
    private BoxCollider2D boxCollider2D;
    private Animator animator;
    private const string MOVE = "move";
    private float maxDist = 40f;
    private bool isMoving = false;
    private const float checkPadding = 0.05f;


    private void Awake()
    {
        animator = GetComponent<Animator>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (isMoving || !GameManager.instance.CanTouch()) return;

        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
         {
            Vector2 touchPos = Input.GetMouseButtonDown(0) ?
                Camera.main.ScreenToWorldPoint(Input.mousePosition) :
                Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position) ;

            if (Physics2D.OverlapPoint(touchPos) == boxCollider2D)
            {
                GameManager.instance.CountTouchTime();
                StartCoroutine(MoveBlock());
            }
        }
    }

    private bool CheckCrash(Vector2 direction, Vector2 originOveride)
    {
        Vector2 size = boxCollider2D.size * (1 - checkPadding);
        Vector2 origin = originOveride + direction * 1.6f;
        float distance = 0f;

        RaycastHit2D hit = Physics2D.BoxCast(
            origin,
            size,
            0f,
            direction,
            distance,
            LayerMask.GetMask("Block")
            );

        return hit.collider != null && hit.collider != boxCollider2D;
    }

    private IEnumerator MoveBlock()
    {
        isMoving = true;
        Vector2 direction = GetDirectionFromName();

        if(direction == Vector2.zero)
        {
            isMoving = false;
            yield break;
        }

        animator.SetBool(MOVE, true);
        SoundManager.instance.PlaySound(moveSound);

        float movedDis = 0f;

        while(movedDis < maxDist)
        {
            if (CheckCrash(direction, transform.position))
            {
                HandleCollision();
                yield break;
            }

            Vector2 nextPos = (Vector2)transform.position + direction * 1.6f;
            transform.position = nextPos;
            movedDis += 1.6f;
            yield return new WaitForSeconds(0.03f);
        }

        FinishMovement();
    }

    private Vector2 GetDirectionFromName()
    {
        if(name.Contains("DownBlock")) return Vector2.down;
        if (name.Contains("UpBlock")) return Vector2.up;
        if (name.Contains("RightBlock")) return Vector2.right;
        if (name.Contains("LeftBlock")) return Vector2.left;
        return Vector2.zero;
    }

    private void HandleCollision()
    {
        SoundManager.instance.PlaySound(varSound);
        animator.SetBool(MOVE, false);
        isMoving = false;
    }

    private void FinishMovement()
    {
        animator.SetBool(MOVE, false);
        isMoving = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "ChainSaw" || collision.CompareTag("CheckCondition"))
        {
            Debug.Log("Trigger va chạm bởi: " + collision.gameObject.name);
            LockHandle lh = GetComponent<LockHandle>();
            if (lh != null)
            {
                Debug.Log("Tìm thấy LockHandler trên " + gameObject.name);
                lh.Check();
            }
            else
            {
                Debug.Log("Không tìm thấy LockHandler trên " + gameObject.name);
            }

            GameManager.instance.BlockDestroyed();
            Destroy(gameObject);
        }
    }
}
