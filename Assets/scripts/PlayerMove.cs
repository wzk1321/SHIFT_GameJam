using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private Rigidbody rb;

    void Start()
    {
        // 获取物体身上的刚体组件
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1. 获取键盘输入的横向和纵向（A/D 是横向，W/S 是纵向）
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // 2. 把输入变成一个移动的力
        Vector3 moveDir = new Vector3(h, 0, v);

        // 3. 让方块移动起来
        transform.Translate(moveDir * moveSpeed * Time.deltaTime);

        // 4. 如果按下了空格键，就跳起来
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}