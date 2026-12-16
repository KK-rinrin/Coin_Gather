using System;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource seSource;
    
    [Header("音楽設定")]
    [SerializeField] private float bgmVolume = 1.0f;
    [SerializeField] private AudioClip bgm;

    [Header("効果音設定")]
    [SerializeField] private float seVolume = 1.0f;
    [SerializeField] private AudioClip jumpSE;
    [SerializeField] private AudioClip bounceSE;
    [SerializeField] private AudioClip beepSE;
    [SerializeField] private AudioClip goalSE;
    [SerializeField] private AudioClip fallSE;
    [SerializeField] private AudioClip decideSE;
    [SerializeField] private AudioClip rotateSE;

    public enum SEtype
    {
        GOAL,
        JUMP,
        BOUNCE,
        BEEP,
        DECIDE,
        FALL,
        ROTATE,
    };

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

    void Start()
    {
        // BGMを再生
        PlayBGM(bgm, bgmVolume);
    }

    void Update()
    {
        // 別の同じコンポーネントが存在する場合は破棄する
        if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    // --- BGM関連 ---

    public void PlayBGM(AudioClip clip, float volume = 1.0f)
    {
        if (clip == null) return;

        // すでに同じBGMが再生中なら何もしない
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume;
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
        seVolume = Mathf.Clamp01(volume);
        seSource.PlayOneShot(clip, seVolume);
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

    public void SetBGMVolume(float volume) 
    {
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume; 
    }
    public void SetSEVolume(float volume)
    {
        seVolume = Mathf.Clamp01(volume);
        seSource.volume = seVolume;
    }


    public void PlaySEtypeof(SEtype type, float volume = 1.0f)
    {
        switch (type)
        {
            case SEtype.JUMP:
                PlaySE(jumpSE, volume);
                break;

            case SEtype.BOUNCE:
                PlaySE(bounceSE, volume);
                break;

            case SEtype.BEEP:
                PlaySE(beepSE, volume);
                break;

            case SEtype.GOAL:
                PlaySE(goalSE, volume);
                break;

            case SEtype.FALL:
                PlaySE(fallSE, volume);
                break;

            case SEtype.DECIDE:
                PlaySE(decideSE, volume);
                break;

            case SEtype.ROTATE:
                PlaySE(rotateSE, volume);
                break;
        }
    }

    public async Awaitable PlaySEtypeofAsync(SEtype type, float volume = 1.0f)
    {
        switch (type)
        {
            case SEtype.JUMP:
                await PlaySEAndWaitAsync(jumpSE, volume);
                break;

            case SEtype.BOUNCE:
                await PlaySEAndWaitAsync(bounceSE, volume);
                break;

            case SEtype.BEEP:
                await PlaySEAndWaitAsync(beepSE, volume);
                break;

            case SEtype.GOAL:
                await PlaySEAndWaitAsync(goalSE, volume);
                break;

            case SEtype.FALL:
                await PlaySEAndWaitAsync(fallSE, volume);
                break;

            case SEtype.DECIDE:
                await PlaySEAndWaitAsync(decideSE, volume);
                break;

            case SEtype.ROTATE:
                await PlaySEAndWaitAsync(rotateSE, volume);
                break;
        }
    }
}