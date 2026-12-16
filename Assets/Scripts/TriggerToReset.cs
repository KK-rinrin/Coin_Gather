using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TriggerToReset : MonoBehaviour
{

    // オブジェクトをどこに移動させる？
    [Header("移動先座標")]
    [SerializeField] private Vector3 m_movePos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {

        // 壁と接触したらmovePos分移動
        if (other.gameObject.CompareTag("Wall"))
        {
            transform.position = m_movePos;
        }
    }
}
