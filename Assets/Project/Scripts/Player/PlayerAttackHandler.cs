using System;
using UnityEngine;

public class PlayerAttackHandler : MonoBehaviour
{
    PlayerInputs playerInputs;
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
        print("Attack");
    }

    
}
