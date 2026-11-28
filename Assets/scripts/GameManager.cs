using UnityEngine;
using UnityEngine.SceneManagement; // 引入场景管理

public class GameManager : MonoBehaviour
{
    void Update()
    {
        // 如果方块掉到了 Y轴 小于 -10 的位置（深坑）
        if (transform.position.y < -10f)
        {
            // 重新加载当前场景（重开）
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}