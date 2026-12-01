using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class UIButton : MonoBehaviour
{
    private InputSystem_Actions m_action;

    [SerializeField][Header("決定音")] private AudioClip m_decideAudio;

    
    [SerializeField]
    [Header("移行するシーン")]
    string m_scene;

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

        if (AudioManager.Instance != null && m_decideAudio != null)
        {
            await AudioManager.Instance.PlaySEAndWaitAsync(m_decideAudio);
        }

        if (!string.IsNullOrEmpty(m_scene))
            SceneManager.LoadScene(m_scene);
        else
            SceneHistory.ReturnToPreviousScene();
    }
}

