
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;

public class Gene : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Rigidbody2D rigidBody2D;
    [SerializeField] private bool canBeSeen;
    [SerializeField] private bool jumpScare;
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
    [SerializeField] private float minDistanceToPlayer;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float mutationStrength;

    public GameObject GetPlayer() => player;
    public bool GetCanBeSeen() => canBeSeen;
    public float GetMinOffset() => minOffset;
    public float GetMiddleOffset() => middleOffset;
    public float GetMaxOffset() => maxOffset;
    public float GetScalarMin() => scalarMin;
    public float GetScalarMiddle() => scalarMiddle;
    public float GetScalarMax() => scalarMax;
    public float GetScore() => score;
    public bool GetJumpScare() => jumpScare;
    public Vector3 GetPosition() => pos;
    public float GetMutataionStrength() => mutationStrength;


    public void SetMinOffset(float _minOffset) => minOffset = _minOffset;
    public void SetMiddleOffset(float _middleOffset) => middleOffset = _middleOffset;
    public void SetMaxOffset(float _maxOffset) => maxOffset = _maxOffset;
    public void SetScore(float _score) => score = _score;
    public void SetPosition(Vector3 _pos) => pos = _pos;
    public void SetMutationStrength(float _mutationStrength) => mutationStrength = _mutationStrength;


    
    private void Start()
    {
        canBeSeen = false;
        jumpScare = false;


        float min = GetMinOffset();
        float middle = GetMiddleOffset();
        float max = GetMaxOffset();

        min = Mathf.Clamp(min + UnityEngine.Random.Range(GetScalarMin(), GetScalarMin()), -2f, 0f);
        middle = Mathf.Clamp(middle + UnityEngine.Random.Range(GetScalarMiddle(), GetScalarMiddle()), -1f, 1f);
        max = Mathf.Clamp(max + UnityEngine.Random.Range(GetScalarMax(), GetScalarMax()), 0f, 2f);

        SetMinOffset(min);
        SetMiddleOffset(middle);
        SetMaxOffset(max);

        float offsetX = UnityEngine.Random.Range(min, max);
        float offsetY = UnityEngine.Random.Range(min, max);


        pos = transform.position + new Vector3(offsetX, offsetY, 0.0f);
    }

    public void CalculatePos()
    {
        float min = GetMinOffset();
        float middle = GetMiddleOffset();
        float max = GetMaxOffset();

        min = Mathf.Clamp(min + UnityEngine.Random.Range(GetScalarMin(), GetScalarMin()), -2f, 0f);
        middle = Mathf.Clamp(middle + UnityEngine.Random.Range(GetScalarMiddle(), GetScalarMiddle()), -1f, 1f);
        max = Mathf.Clamp(max + UnityEngine.Random.Range(GetScalarMax(), GetScalarMax()), 0f, 2f);

        SetMinOffset(min);
        SetMiddleOffset(middle);
        SetMaxOffset(max);

        float offsetX = UnityEngine.Random.Range(min, max);
        float offsetY = UnityEngine.Random.Range(min, max);


        pos = transform.position + new Vector3(offsetX, offsetY, 0.0f);
    }

    private void CalculateDistance()
    {
        distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
    }

    public bool IsInRange()
    {
        CalculateDistance();
        return distanceToPlayer <= minDistanceToPlayer;
    }
    public void Move()
    {
        Vector2 nextStep = Vector2.MoveTowards(transform.position, pos, moveSpeed * Time.fixedDeltaTime);
        rigidBody2D.MovePosition(nextStep);
        if (canBeSeen)
        {
            jumpScare = false;
            return;
        }


        if (IsInRange())
        {
            jumpScare = true;
        }
    }

    public void CalculateCanBeSeen()
    {
        Vector3 normalizedPlayerToEnemy =   transform.position - player.transform.position;
        normalizedPlayerToEnemy.Normalize();
        pDotA = Vector3.Dot(player.transform.right.normalized, normalizedPlayerToEnemy);
        canBeSeen = pDotA > 0.0f;
    }

    public void CalculateMovement()
    {
        CalculateCanBeSeen();
        if (canBeSeen) return;
        Move();
    }
    public void CalculateFitness()
    {
        score = -(0.7f * pDotA + distanceToPlayer / minDistanceToPlayer);
    }


    public void ApplyCrossOver(Gene parentA, Gene parentB)
    {
        minOffset = (parentA.minOffset + parentB.minOffset) * 0.5f;
        middleOffset = (parentA.middleOffset + parentB.middleOffset) * 0.5f;
        maxOffset = (parentA.maxOffset + parentB.maxOffset) * 0.5f;
    }

    public void ApplyMutation(Gene mutatedGene)
    {
        minOffset = mutatedGene.minOffset;
        middleOffset = mutatedGene.middleOffset;
        maxOffset = mutatedGene.maxOffset;
    }
    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.gameObject == player) return;
        isColliding = true;
    }

    


}