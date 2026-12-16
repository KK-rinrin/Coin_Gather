using UnityEngine;
using UnityEngine.UI; // Buttonを扱うために必要

public class StageSelectManager : MonoBehaviour
{
    [Header("ステージ1から順番にボタンを登録する")]
    [SerializeField] private Button[] stageButtons;

    // 保存用のキー名
    private const string UnlockedStageKey = "UnlockedStage";

    private void Start()
    {
        UpdateStageButtons();
    }

    public void UpdateStageButtons()
    {
        // 解放済みの最大ステージ番号を取得（初期値は 1 ＝ ステージ1だけ解放）
        int unlockedStage = PlayerPrefs.GetInt(UnlockedStageKey, 1);

        for (int i = 0; i < stageButtons.Length; i++)
        {
            // i は 0 から始まるため、ステージ番号は (i + 1)
            int stageNumber = i + 1;

            // 解放済みステージ番号以下なら有効（true）、それより大きければ無効（false）
            bool isUnlocked = stageNumber <= unlockedStage;
            stageButtons[i].interactable = isUnlocked;
        }
    }
}