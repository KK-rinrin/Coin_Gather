using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerToRestart : MonoBehaviour
{
    // 現在のシーンの名前
    private string m_currentScene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_currentScene = SceneManager.GetActiveScene().name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public async void OnTriggerEnter(Collider other)
    {

        // プレイヤーかアイテムが落ちてきたら場外判定（リスタート）
        if (other.gameObject.CompareTag("Player") ||
        other.gameObject.CompareTag("Item"))
        {
            // 落下音を鳴らしてリスタート
            await AudioManager.Instance.PlaySEtypeofAsync(AudioManager.SEtype.FALL);
            SceneManager.LoadScene(m_currentScene);

        }
    }
}
