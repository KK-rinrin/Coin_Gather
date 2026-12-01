using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class TitleJumping : MonoBehaviour
{
    // 初期ジャンプ間隔
    [SerializeField] public float m_jumpInterval = 0.2f;

    // ジャンプ待機時間
    [SerializeField] static public float m_jumpDuring = 3.0f;

    // ジャンプ強度
    [SerializeField] public float m_jumpPow = 8.0f;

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

    private float m_step;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_characterController = GetComponent<CharacterController>();

        // 開始時にx座標の絶対値分だけマイナスにオフセットしておく
        // （xが負の座標にあっても正の値にならず、一斉ジャンプを防いで外側へ順に跳ぶ）
        m_step = -Mathf.Abs(transform.position.x) * m_jumpInterval;
    }

    // Update is called once per frame
    void Update()
    {
        m_velocity = Vector3.zero;

        Jump();

        Gravity();

        m_characterController.Move(m_velocity);
    }

    private void Jump()
    {
        // x座標の位置によってジャンプのタイミングを変える(xが1違うごとにjumpInterval秒かかる)
        m_step += Time.deltaTime;

        if (m_characterController.isGrounded && m_step >= 0.0f)
        {
            m_speedGravity = -m_jumpPow;

            // 次のジャンプまでの待機時間（全員共通）を設定
            m_step = -m_jumpDuring;
        }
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

            // 最大落下速度でクランプ
            m_speedGravity = Mathf.Min(m_speedGravity, k_maxSpeedGravity);
        }

        // 移動量へ反映
        m_velocity += k_gravityDir * m_speedGravity * Time.deltaTime;
    }
}