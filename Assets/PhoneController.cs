using UnityEngine;

public class PhoneController : MonoBehaviour
{
    void Start()
    {
        Input.gyro.enabled = true;
    }

    void Update()
    {
        Quaternion q = Input.gyro.attitude;

        Quaternion phoneRotation = new Quaternion(
            q.x,
            q.y,
            -q.z,
            -q.w
        );

        Quaternion axisCorrection =
            Quaternion.Euler(90f, 0f, 0f);

        // ★ 順番が重要
        transform.rotation =
            axisCorrection * phoneRotation;
    }
}