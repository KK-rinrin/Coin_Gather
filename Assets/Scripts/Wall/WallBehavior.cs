using System.Data;
using UnityEngine;

public class WallBehavior : MonoBehaviour
{
    public enum WallType
    {
        Damage,
        Jump,
        Locked,
        Goal
    }

    [Header("オブジェクト種別")]
    [SerializeField] private WallType m_wallType;

    [Header("ジャンプ速度")]
    [SerializeField] private float m_jumpForce = 12.0f;


    // スコアマネージャー
    private ScoreManager m_scoreManager;

    void Awake()
    {
        m_scoreManager = Object.FindFirstObjectByType<ScoreManager>();
    }
    void OnDisable()
    {
    }

    public void OnHit(GameObject other)
    {

        // 衝突通知が複数回来ても処理は一度だけ行う
        if (other == null || !other.activeSelf) return;

        // タグ識別
        bool isPlayer = other.CompareTag("Player");
        bool isItem = other.CompareTag("Item");

        if (!isPlayer && !isItem)
        {
            // どちらでもないなら無視
            return;
        }

        switch (m_wallType)
        {
            case WallType.Damage:
                if (isPlayer)
                {
                    // ダメージ床に触れたコイン（プレイヤー）を消す
                    other.SetActive(false);
                    Destroy(other);

                    // 失敗音を流す
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySEtypeof(AudioManager.SEtype.BEEP);

                }
                break;

            case WallType.Jump:
                CharacterBase character =
                    other.GetComponent<CharacterBase>();

                if (character != null)
                {

                    // 法線方向を求める（ローカル法線をワールド座標に変換しなければならない）
                    Vector3 normal = transform.TransformDirection(Vector3.up);

                    // ジャンプ力を与える
                    character.Bounce(m_jumpForce, normal);

                    // ｼﾞｬﾝﾌﾟ音を流す
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySEtypeof(AudioManager.SEtype.BOUNCE);
                }
                break;

            case WallType.Locked:
                // 通常の壁として移動を遮る
                break;

            case WallType.Goal:

                // ゴールに着いたオブジェクトは無効化
                other.SetActive(false);

                if (isPlayer)
                {
                    // マネージャーに到達を通知する
                    if (m_scoreManager != null)
                    {
                        m_scoreManager.GainScore();
                    }
                }
                else if (isItem)
                {
                    WallBehavior[] allWalls =
                        Object.FindObjectsByType<WallBehavior>(
                            FindObjectsSortMode.None);

                    foreach (WallBehavior wall in allWalls)
                    {
                        if (wall.m_wallType == WallType.Locked)
                        {
                            wall.gameObject.SetActive(false);
                            Destroy(wall.gameObject);

                        }
                    }
                }

                Destroy(other);

                // ゴール音を流す
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlaySEtypeof(AudioManager.SEtype.GOAL);

                break;
        }
    }

    // 壁タイプGetter
    public WallType GetWallType()
    {
        return m_wallType;
    }
}