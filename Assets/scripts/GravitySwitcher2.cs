using UnityEngine;

public class GravitySwitcher2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // 如果你按下了左Shift键
        if (Input.GetKey(KeyCode.LeftShift))
        {
            // 把重力改为向上
            Physics.gravity = new Vector3(0, 9.81f, 0);
        }
        // 否则（没按的时候）
        else
        {
            // 把重力改回向下
            Physics.gravity = new Vector3(0, -9.81f, 0);
        }
    }
    // 当有东西进入触发器时
    void OnTriggerEnter(Collider other)
    {
        // 如果撞到的东西的标签是 "Goal"
        if (other.CompareTag("Goal"))
        {
            // 把方块变成蓝色，代表胜利
            GetComponent<Renderer>().material.color = Color.blue;
        }
    }
}
