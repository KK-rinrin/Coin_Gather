using System;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

[RequireComponent(typeof(Button))]
public class UIButton : MonoBehaviour
{
    private InputSystem_Actions m_action;

    [SerializeField]
    [Header("移行するシーン(OnButtonPressedで呼び出し)")]
    private string m_scene;

    [SerializeField]
    [Header("回転させるステージ")]
    private Transform m_stage;

    [SerializeField]
    [Header("ステージ回転ベクトル")]
    private Vector3 m_rotateAxis;


    private bool m_isPressed = false;


    void Awake()
    {
        m_action = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        m_action?.UI.Click.Enable();
    }

    private void OnDisable()
    {
        m_action?.UI.Click.Disable();
    }

    private void OnDestroy()
    {
        m_action?.Dispose();
    }

    // 押されたらシーン遷移
    public async void OnButtonPressed()
    {
        if (m_isPressed) return;
        m_isPressed = true;

        if (AudioManager.Instance != null)
        {
            await AudioManager.Instance.PlaySEtypeofAsync(AudioManager.SEtype.DECIDE);
        }

        if (!string.IsNullOrEmpty(m_scene))
            SceneManager.LoadScene(m_scene);
        else
            SceneHistory.ReturnToPreviousScene();
    }

    public void OnRotateButtonPressed()
    {
            m_stage?.Rotate(m_rotateAxis);
    }

    public void ExitGame()
    {
        // ゲームを終了する
        UnityEngine.Application.Quit();

    }
}

