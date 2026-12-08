using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;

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
        rigidBody2D = this.AddComponent<Rigidbody2D>();
        if (score == -1.0f) return;

        Vector2 nextStep = Vector2.MoveTowards(rigidBody2D.position,pos, moveSpeed * Time.fixedDeltaTime);
        rigidBody2D.MovePosition(nextStep);
    }

    public bool CalculateCanBeSeen()
    {
        pDotA = Vector3.Dot(player.transform.right, player.transform.right - transform.right);
        canBeSeen = pDotA >= 0.0f;
        return canBeSeen;

    }
    public float CalculateFitness(Vector3 candidatePos, Vector3 candidateRight)
    {
        player = GameObject.FindGameObjectWithTag("Player");
        Vector3 pos = candidatePos;
        Vector3 playerPos = player.transform.position;
        float distanceToPlayer = Vector3.Distance(playerPos, pos);

        Vector3 dirToTarget = (pos - playerPos).normalized;

        float dotForward = Vector3.Dot(player.transform.forward, dirToTarget);
        float dotRight = Vector3.Dot(player.transform.right, dirToTarget);
        float dotUp = Vector3.Dot(player.transform.up, dirToTarget);

        float halfFovAngle = 45f;
        bool isInFov = dotForward >= Mathf.Cos(halfFovAngle * Mathf.Deg2Rad);

        
        canBeSeen = false;

        if (distanceToPlayer <= 10.0f && isInFov)
        {
            if (!Physics.Linecast(playerPos, pos, obstacleMask))
            {
                canBeSeen = true;
            }
        }

        if (canBeSeen)
        {
            return -1.0f;
        }

        float behindScore = (-dotForward + 1.0f) * 0.5f;
        float lateralStealth = 1.0f - Mathf.Abs(dotRight);
        float verticalStealth = 1.0f - Mathf.Abs(dotUp);

        float stealthScore = (behindScore * 0.6f) + (lateralStealth * 0.2f) + (verticalStealth * 0.2f);
        float distanceScore = 1.0f - Mathf.Clamp01(Mathf.Abs(distanceToPlayer - 2.5f) / 5.0f);

        float score = (stealthScore * 0.7f) + (distanceScore * 0.3f);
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
