using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;

public class Gene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject player;
    [SerializeField] private Rigidbody2D rigidBody2D;
    [SerializeField] private bool canBeSeen;
    [SerializeField] private float pDotA;
    [SerializeField] private float pDotR;
    [SerializeField] private float pDotU;
    [SerializeField] private float pDotUI;
    [SerializeField] private float minOffset;
    [SerializeField] private float middleOffset;
    [SerializeField] private float maxOffset;
    [SerializeField] private float scalarMin;
    [SerializeField] private float scalarMiddle;
    [SerializeField] private float scalarMax;
    [SerializeField] private float score;
    [SerializeField] private float moveSpeed;
    [SerializeField] private bool isColliding;
    [SerializeField] private Vector3 pos;
    [SerializeField] private float distanceToPlayer;
    [SerializeField] private LayerMask obstacleMask;

    public GameObject GetPlayer() => player;
    public bool GetCanBeSeen() => canBeSeen;
    public float GetMinOffset() => minOffset;
    public float GetMiddleOffset() => middleOffset;
    public float GetMaxOffset() => maxOffset;
    public float GetScalarMin() => scalarMin;
    public float GetScalarMiddle() => scalarMiddle;
    public float GetScalarMax() => scalarMax;
    public float GetScore() => score;
    public Vector3 GetPosition() => pos;


    public void SetMinOffset(float _minOffset) => minOffset = _minOffset;
    public void SetMiddleOffset(float _middleOffset) => middleOffset = _middleOffset;
    public void SetMaxOffset(float _maxOffset) => maxOffset = _maxOffset;
    public void SetScore(float _score) => score = _score;
    public void SetPosition(Vector3 _pos) => pos = _pos;


    public void Move()
    {
        
        if (score <= 0.3f) return;

        Vector2 nextStep = Vector2.MoveTowards(rigidBody2D.position,pos, moveSpeed * Time.fixedDeltaTime);
        rigidBody2D.MovePosition(nextStep);
    }

    public float CalculateFitness(Vector3 candidatePos)
    {
        pos = candidatePos;
        Vector3 playerPos = player.transform.position;
        distanceToPlayer = Vector3.Distance(playerPos, pos);

        if (distanceToPlayer > 5.0f)
        {
            canBeSeen = false;
            score = -1.0f;
            return score;
        }
        Vector2 moveDir = ((Vector2)pos - rigidBody2D.position);
        RaycastHit2D pathBlocked = Physics2D.CircleCast(rigidBody2D.position,0.35f, moveDir.normalized,moveDir.magnitude,obstacleMask);
        if (pathBlocked.collider != null && pathBlocked.collider.gameObject != player)
        {
            score = -1.0f;
            return score;
        }

        Vector3 dirFromPlayer = (pos - playerPos).normalized;
        pDotA = Vector3.Dot(player.transform.right, dirFromPlayer);
        pDotR = Vector3.Dot(-player.transform.right, dirFromPlayer);
        pDotU = Vector3.Dot(player.transform.up, dirFromPlayer);
        pDotUI = Vector3.Dot(-player.transform.up, dirFromPlayer);


        canBeSeen = ((pDotU >= 0.0f && pDotA >= 0.0f) || (pDotR >= 0.0f && pDotUI >= 0.0f));

        if (canBeSeen)
        {
            score = -1.0f;
            return score;
        }

        float[] stealthScore = new float[4] { pDotA, pDotR, pDotU, pDotUI } ;
        float sum = 0.0f;
        int i = 0;
        foreach (var s in stealthScore)
        {
            stealthScore[i] =  s >= 0.0f ? -s : 0.8f;
            sum += stealthScore[i];
            i++;
        }
        sum /= 4.0f;
        float distanceScore = 1.0f - Mathf.Clamp01(Mathf.Abs(distanceToPlayer - 2.5f) / 5.0f);

        score = (sum * 0.7f) + (distanceScore * 0.3f);
        return score;
    }


    public void ApplyCrossOver(Gene parentA, Gene parentB)
    {
        minOffset = (parentA.minOffset + parentB.minOffset) * 0.5f;
        middleOffset = (parentA.middleOffset + parentB.middleOffset) * 0.5f;
        maxOffset = (parentA.maxOffset + parentB.maxOffset) * 0.5f;
    }

    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.gameObject == player) return;
        isColliding = true;
    }
}
