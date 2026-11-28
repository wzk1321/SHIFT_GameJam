using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 获取键盘的左右前后
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // 让方块在水平方向移动（不改变Y轴，Y轴交给重力控制）
        Vector3 moveDir = new Vector3(h, 0, v);
        transform.Translate(moveDir * moveSpeed * Time.deltaTime);
    }
}