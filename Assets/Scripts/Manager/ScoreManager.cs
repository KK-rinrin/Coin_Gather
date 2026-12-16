using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

// スコア（コイン収集枚数）と、スコア条件達成でシーン切替を管理するクラス

public class ScoreManager : MonoBehaviour
{
    // ゴールしたコインの枚数（スコア）
    private int m_score = 0;
    // ゴール条件のスコア（デフォルトはコインの枚数）
    private int m_goalScore = 99;
    // シーン遷移の二重呼び出し防止フラグ
    private bool m_isTransitioning = false;

    private string m_scoreKey = "Score";

    [Header("スコアマネージャー")]
    [SerializeField]private ScoreManager m_scoreManager;

    private void Awake()
    {
        // インスペクターで未設定の場合、シーン内から自動取得する
        if (m_scoreManager == null)
        {
            m_scoreManager = Object.FindFirstObjectByType<ScoreManager>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ゴール条件のスコアを、シーン内のコインの枚数に設定する
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Player");

        // ゴール条件：コイン枚数の70%（20枚までは100%）
        m_goalScore = Mathf.RoundToInt(coins.Length * 0.7f);
        if (m_goalScore < 20)
        {
            m_goalScore = Mathf.Min(20, coins.Length);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (m_isTransitioning) return;

        // シーン内のコインの枚数
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Player");

        // コインの残り枚数＋獲得スコアがゴールと等しければゲーム続行
        if (coins.Length + m_score == m_goalScore)
        {
            if (m_score >= m_goalScore)
            {
                // ゴール条件のスコアを達成した場合
                m_isTransitioning = true;
                PlayerPrefs.Save();
                SceneManager.LoadScene("GameClearScene");

            }
            return;
        }
        else if (coins.Length < m_goalScore)
        { 
            // ゴール条件のスコアを残り枚数が下回った場合
            m_isTransitioning = true;
            SceneHistory.LoadSceneWithHistory("GameOverScene");
        }

    }
    void OnGUI()
    {
        // スコア表示
        GUI.Label(new Rect(64, 64, 200, 80), "スコア: " + m_score);
    }


    public void GainScore(int points = 1)
    {
        // スコア増加
        m_score += points;

        // 保存する
        PlayerPrefs.SetInt(m_scoreKey, m_score);
    }
}
