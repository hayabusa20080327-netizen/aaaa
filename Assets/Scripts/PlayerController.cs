using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("プレイヤー操作")]
    [Tooltip("入力"), SerializeField]
    private InputActionReference moveAction;
    [Tooltip("ジャンプ入力"), SerializeField]
    private InputActionReference jumpAction;
    [Tooltip("移動速度"), SerializeField]
    private float moveSpeed;
    [Tooltip("ジャンプ力"), SerializeField]
    private float jumpPower;
    [Tooltip("回転速度"), SerializeField]
    private float rotationSmoothTime=0.12f;
    [Header("重力")]
    [Tooltip("常にかけ続ける最小重力"), SerializeField]
    private float minGravity=2.0f;
    [Tooltip("最大重力"), SerializeField]

    private float rotationVelocity = 0.0f;
    private float targetRotation = 0.0f;
    private float currentSpeed = 0.0f;
    
    private float maxGravity=10.0f;
    private float gravity=0.0f;
    private Vector2 input;
    private CharacterController cc;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc = GetComponent<CharacterController>();
        animator=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        input = moveAction.action.ReadValue<Vector2>();

        Gravity();
        Jump();
        Move();
        Rotate();
        SetAnimation();
    }
    void Gravity()
    {
        if (!cc.isGrounded)
        {
            gravity += Physics.gravity.y * Time.deltaTime;

            if (-maxGravity > gravity)
            {
                gravity = -maxGravity;
            }
        }
        else
        {
            gravity = -minGravity;
        }
    }
    void Jump()
    {
        bool isGround = cc.isGrounded;
        bool inputJump = jumpAction.action.WasPressedThisFrame();
        if (inputJump && isGround)
        {
            gravity = jumpPower;
        }
    }

    void Move()
    {
        currentSpeed = moveSpeed * input.magnitude;
        float speed = currentSpeed * Time.deltaTime;
        Vector3 vertical = new Vector3(0.0f, gravity, 0.0f) * Time.deltaTime;
        Vector3 axis = Quaternion.Euler(0.0f, targetRotation, 0.0f) * Vector3.forward;
        cc.Move(speed*axis + vertical);
    }
    void Rotate()
    {
        if (input.magnitude!=0.0f)
        {
            float inputRotate = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;
            targetRotation = inputRotate + Camera.main.transform.eulerAngles.y;
        //https://docs.unity3d.com/ja/2018.4/ScriptReference/Mathf.SmoothDampAngle.html
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetRotation, ref rotationVelocity, rotationSmoothTime);
            //プレイヤー
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
        }
    }
    private void SetAnimation()
    {
        animator.SetFloat("speed", currentSpeed / moveSpeed);
        animator.SetBool("Ground", cc.isGrounded);
    }
}