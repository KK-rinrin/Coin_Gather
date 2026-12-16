using UnityEngine;

public class SceneBGM : MonoBehaviour
{
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private float volume = 1.0f;

    private void Start()
    {
        // BGM設定がなければ無視（前のシーンのBGMを維持）
        if (bgmClip == null) return;

        // BGM再生
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(bgmClip, volume);
        }
    }
}