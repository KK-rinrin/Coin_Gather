using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(CharacterController))]
public class CharacterBase : MonoBehaviour
{
    // 移動スピード
    [SerializeField] public float m_speedMove = 10.0f;

    // ジャンプ強度
    [SerializeField] public float m_jumpPow = 8.0f;

    // 入力制御用
    private InputSystem_Actions m_inputActions;

    // 重力加速度（地球の重力加速度: 約9.81m/s^2）
    private readonly float k_gravity = 9.81f;

    // 重力方向
    private readonly Vector3 k_gravityDir = Vector3.down;

    // 最大落下速度
    private const float k_maxSpeedGravity = 50.0f;

    // 落下速度
    private float m_speedGravity = 0.0f;

    // 移動量
    private Vector3 m_velocity;

    // キャラクターコントローラ
    private CharacterController m_characterController;

    private void Awake()
    {
        // インスタンス生成は自身の初期化（Awake）で行う
        m_inputActions = new InputSystem_Actions();

        // キャラクターコントローラ取得
        m_characterController = GetComponent<CharacterController>();
    }
    private void OnEnable()
    {
        // オブジェクトがアクティブになったタイミング
        m_inputActions.Player.Enable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // FPS固定などの全体設定は、ゲーム開始準備（Start）に残す
        // （※将来的にGameManager等へ移動）
        Application.targetFrameRate = 60;
    }
    private void Update()
    {

        // 移動量をリセット
        // ( 慣性を付けたい場合は修正 )
        m_velocity = Vector3.zero;

        // 移動量計算
        Move();

        // ジャンプ処理
        Jump();

        // 重力計算
        Gravity();

        // キャラクターコントローラ用の移動処理
        m_characterController.Move(m_velocity);

        // 回転は常にカメラ方向を向く
        
    }

    private void Move()
    {
        // 入力情報の取得
        Vector2 inputDir = m_inputActions.Player.Move.ReadValue<Vector2>();

        // 入力情報をXZベクトルに変換
        Vector3 moveDir = new Vector3(inputDir.x, 0.0f, inputDir.y);

        // カメラの回転を加える
        moveDir = Camera.main.transform.rotation * moveDir;

        // XZ方向にする
        moveDir.y = 0.0f;

        // 正規化
        moveDir.Normalize();

        // 移動量(方向×スピード)
        m_velocity += moveDir * m_speedMove * Time.deltaTime;

    }
    private void Jump()
    {
        // 接地している場合のみ
        if (m_characterController.isGrounded)
        {
            // 入力情報の取得
            bool isTrigger = m_inputActions.Player.Jump.triggered;

            // 押した瞬間
            if (isTrigger)
            {
                // ジャンプ力を加算
                m_speedGravity -= m_jumpPow;
                
                // ジャンプ時の効果音を再生
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySEtypeof(AudioManager.SEtype.JUMP);
                }
            }
        }
    }
    // 跳ね返り処理
    public void Bounce(float jumpForce, Vector3 jumpVec)
    {
        // 上方向へ跳ねる
        m_speedGravity -= jumpForce * jumpVec.y;

        // 要望：壁に跳ね返る方向に打ち出したい
    }
    private void Gravity()
    {
        // 落下中かつ接地している場合のみ、重力を加算
        if (m_speedGravity > 0.0f && m_characterController.isGrounded)
        {
            // 接地しているので最小値
            m_speedGravity = 1.0f;

        }
        else
        {
            // 重力加速度
            m_speedGravity += k_gravity * Time.deltaTime;

            // 落下中かつ接地している場合のみ、重力を加算
            m_speedGravity = Mathf.Min(m_speedGravity, k_maxSpeedGravity);

        }

        // 移動量へ反映
        m_velocity += k_gravityDir * m_speedGravity * Time.deltaTime;
    }

    // 障害物にぶつかった時の処理
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // ぶつかった相手（壁）から WallBehavior を取得
        WallBehavior wall = hit.collider.GetComponentInParent<WallBehavior>();

        // WallBehavior がアタッチされていない場合は無視
        if (wall == null) { return; }

        wall.OnHit(gameObject);
    }

    private void OnDisable()
    {
        // 非アクティブ時に入力を無効化する
        m_inputActions.Player.Disable();
    }
    private void OnDestroy()
    {
        // メモリ解放
        m_inputActions.Dispose();
    }

}
