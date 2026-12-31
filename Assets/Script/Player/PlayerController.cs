using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    private Movement movement;
    private Vector2 moveInput;
    private Animator animator;

    private void Awake()
    {
        movement = GetComponent<Movement>();
        animator    =  GetComponent<Animator>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    // 3. 입력받은 값을 Movement에 전달하여 실제 이동 실행
    private void FixedUpdate()
    {
        movement.Move(moveInput);
        FilpX(moveInput.x);
    }

    private void FilpX(float x)
    {
        if (x == 0) return;

        Vector3 scale = Vector3.one;
        scale.x  = (x < 0) ? -1 : 1;
        transform.localScale = scale;
        //  Debug.Log(x);
    }


}
