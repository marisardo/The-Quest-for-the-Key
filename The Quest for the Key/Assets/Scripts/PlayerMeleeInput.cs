using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using MoreMountains.CorgiEngine;

public class PlayerMeleeInput : MonoBehaviour
{
    public Animator animator;         // Player animator
    public CorgiController movement;        // Referência ao CorgiController
    public string meleeParam = "MeleeAttacking"; // Name of the animator boolean
    public float attackDuration = 0.5f; // animation duration (aprox.)

    private InputManager inputManager;
    private Character character;

    private Vector2 originalMaxVelocity;

    public float dashIntensity=100f;

    void Awake()
    {
        if (inputManager == null)
        {
            inputManager = FindObjectOfType<InputManager>();
        }

        character = this.GetComponent<Character>();

        originalMaxVelocity = movement.Parameters.MaxVelocity;

    }

    void Update()
    {
        bool isAttacking = animator.GetBool(meleeParam);

        if (!isAttacking && Input.GetButtonDown("Player1_MeleeAttack"))
        {
            MeleeAttack();
        }
    }

    void MeleeAttack()
    {

        // activate bool
        animator.SetBool(meleeParam, true);

        animator.SetTrigger("MeleeAttackTrigger");

        // deactivate after attackDuration
        Invoke(nameof(StopAttack), attackDuration);

        if (movement.State.IsGrounded)
        {
            // Make horizontal speed ZERO
            Vector2 newMaxVel = originalMaxVelocity;
            newMaxVel.x = 0f;
            movement.Parameters.MaxVelocity = newMaxVel;
        }
        else if (!movement.State.IsGrounded)
        {
            float direction = character.IsFacingRight ? 1f : -1f; // 1 = right, -1 = left


            Vector2 attackForce = new Vector2(direction * dashIntensity, 0f);

            movement.SetForce(attackForce);
        }
    }

    void StopAttack()
    {
        animator.SetBool(meleeParam, false); //Unlock new inputs after attack time

        movement.Parameters.MaxVelocity = originalMaxVelocity; //Retore regular horizontal speed
    }
}
