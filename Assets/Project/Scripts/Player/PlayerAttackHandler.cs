using System;
using Unity.Mathematics;
using UnityEngine;

public class PlayerAttackHandler : MonoBehaviour
{
    PlayerInputs playerInputs;
    [SerializeField]Transform bullet;
    [SerializeField]Transform bulletPoint;
    void Start()
    {
        playerInputs = GetComponent<PlayerInputs>();

        playerInputs.OnAttackEvent += DoAttack;
    }

    private void DoAttack()
    {
        Attack();
    }

    private void Attack()
    {
        Instantiate(bullet,bulletPoint.transform.position,quaternion.identity);
    }

    
}
