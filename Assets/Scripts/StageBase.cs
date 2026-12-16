using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class StageBase : MonoBehaviour
{
    // 入力制御用
    private InputSystem_Actions m_inputActions;
    [SerializeField] private float m_rotateSpeed = 0.1f; // 回転率

    private Quaternion m_targetRotation;

    private bool m_isRotating = false;

    private const float k_rotateAngle = 90.0f; // 回転角度

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        // インスタンス生成は自身の初期化（Awake）で行う
        m_inputActions = new InputSystem_Actions();

        m_targetRotation = transform.rotation;
    }

    // Update is called once per frame
    void OnEnable()
    {
        m_inputActions.Stage.Enable();
    }

    void Update()
    {
        // 回転アニメーションが完了するまで次の入力を受け付けない
        if (!m_isRotating) 
        { 
            CheckInput(); 
        } 

        // 現在の回転から目標の Quaternion へ補間
        transform.rotation = Quaternion.Lerp(transform.rotation,m_targetRotation, m_rotateSpeed); 

        // 目標角度に到達したらフラグを解除
        if (Quaternion.Angle(transform.rotation, m_targetRotation) < 0.01f)
        { 
            transform.rotation = m_targetRotation;
            m_isRotating = false;
        }

       
    }

    private void CheckInput()
    {
        // 回転入力をチェックしてステージを回転させる
        if (m_inputActions.Stage.RotX.WasPressedThisFrame())
        {
            Rotate(Vector3.right);
        }
        else if (m_inputActions.Stage.Rot_X.WasPressedThisFrame())
        {
            Rotate(Vector3.left);
        }
        else if (m_inputActions.Stage.RotZ.WasPressedThisFrame())
        {
            Rotate(Vector3.forward);
        }
        else if (m_inputActions.Stage.Rot_Z.WasPressedThisFrame())
        {
            Rotate(Vector3.back);
        }
        else
        {
            return;
        }

    }

    public void Rotate(Vector3 axis)
    {
        // 回転を行列に
        Quaternion rotDelta = Quaternion.AngleAxis(k_rotateAngle, axis);

        // 回転更新
        m_targetRotation = rotDelta * m_targetRotation;

        m_isRotating = true;

        // 回転音を鳴らす
        if (m_isRotating && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySEtypeof(AudioManager.SEtype.ROTATE);
        }
    }

    void OnDisable()
    {
        m_inputActions.Stage.Disable();
        // メモリ解放
        m_inputActions.Dispose();
    }

}
