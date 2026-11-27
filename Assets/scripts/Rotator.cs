using UnityEngine;

public class Rotator : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // 让物体沿着Y轴旋转，每秒转30度
        transform.Rotate(new Vector3(0, 30, 0) * Time.deltaTime);
    }
}