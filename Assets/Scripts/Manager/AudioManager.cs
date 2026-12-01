using System;
using System.Threading;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;

    private void Awake()
    {
        // シングルトン化（シーン遷移しても破棄されないようにする）
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーン遷移しても破棄されないようにする
        DontDestroyOnLoad(gameObject);

        // Inspectorで未割り当ての場合は自動生成する
        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
        }

        if (seSource == null)
        {
            seSource = gameObject.AddComponent<AudioSource>();
            seSource.loop = false;
            seSource.playOnAwake = false;
        }
    }

    // --- BGM関連 ---

    public void PlayBGM(AudioClip clip, float volume = 1.0f)
    {
        if (clip == null) return;

        // すでに同じBGMが再生中なら何もしない
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.volume = volume;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    // --- SE（効果音）関連 ---

    /// <summary>
    /// SEを即座に再生（待機しない）
    /// </summary>
    public void PlaySE(AudioClip clip, float volume = 1.0f)
    {
        if (clip == null) return;
        seSource.PlayOneShot(clip, volume);
    }

    /// <summary>
    /// SEを再生し、鳴り終わるまで待機する
    /// </summary>
    public async Awaitable PlaySEAndWaitAsync(AudioClip clip, float volume = 1.0f, CancellationToken cancellationToken = default)
    {
        if (clip == null) return;

        // 呼び出し元のトークンと、AudioManager自体の破棄トークンを結合
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            destroyCancellationToken
        );

        seSource.PlayOneShot(clip, volume);

        float duration = clip.length / Mathf.Abs(seSource.pitch);
        await Awaitable.WaitForSecondsAsync(duration, linkedCts.Token);
    }

    // --- 音量設定 ---

    public void SetBGMVolume(float volume) => bgmSource.volume = Mathf.Clamp01(volume);
    public void SetSEVolume(float volume) => seSource.volume = Mathf.Clamp01(volume);
}