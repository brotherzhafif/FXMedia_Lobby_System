using Mirror;
using UnityEngine;

public class PlayerAnimationController : NetworkBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (!isLocalPlayer) return;

        if (animator == null) return;

        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        // Mengatur parameter "Speed" di Animator lokal player yang memiliki otoritas.
        // Parameter ini akan dipropagasi otomatis ke client lain oleh NetworkAnimator tanpa perlu [Command] atau [ClientRpc].
        float speed = Mathf.Max(Mathf.Abs(moveInput), Mathf.Abs(turnInput));
        animator.SetFloat("Speed", speed);
    }
}
