using UnityEngine.SceneManagement;

/// <summary>
/// 直前のシーンを保存・ロードできる
/// </summary>
public static class SceneHistory
{
    // 遷移元のシーン名を保存しておく変数（初期値はタイトル画面などにしておくと安全）
    public static string PreviousSceneName { get; private set; } = "TitleScene";

    /// <summary>
    /// 現在のシーン名を記録してから、指定したシーンへ移動する
    /// </summary>
    public static void LoadSceneWithHistory(string nextSceneName)
    {
        // 移動する前に「今いるシーンの名前」を保存する（同じシーンへの再遷移時は上書きしない）
        string currentSceneName = SceneManager.GetActiveScene().name;
        if (currentSceneName != nextSceneName)
        {
            PreviousSceneName = currentSceneName;
        }

        // 次のシーンへ移動
        SceneManager.LoadScene(nextSceneName);
    }

    /// <summary>
    /// 保存しておいた「遷移元のシーン」に戻る
    /// </summary>
    public static void ReturnToPreviousScene()
    {
        SceneManager.LoadScene(PreviousSceneName);
    }
}
