using UnityEngine;

public class PhoneController : MonoBehaviour
{
    [SerializeField] private Vector3 axisCorrectionEuler =
        new Vector3(90f, 0f, 0f);

    private Quaternion receivedRotation = Quaternion.identity;
    private Quaternion initialPhoneRotation = Quaternion.identity;
    private bool hasRotation;
    private bool calibrated;

    // UDPPositionReceiverから呼ばれる
    public void SetRotation(Quaternion rotation)
    {
        float magnitude = Mathf.Sqrt(
            rotation.x * rotation.x +
            rotation.y * rotation.y +
            rotation.z * rotation.z +
            rotation.w * rotation.w
        );

        if (magnitude < 0.0001f)
            return;

        receivedRotation = new Quaternion(
            rotation.x / magnitude,
            rotation.y / magnitude,
            rotation.z / magnitude,
            rotation.w / magnitude
        );

        hasRotation = true;
    }

    void LateUpdate()
    {
        if (!hasRotation)
            return;

        if (!calibrated)
        {
            initialPhoneRotation = receivedRotation;
            calibrated = true;
        }

        // 開始時のスマホ姿勢からの差分だけをCubeへ反映する。
        Quaternion relativeRotation =
            Quaternion.Inverse(initialPhoneRotation) *
            receivedRotation;

        Quaternion axisCorrection =
            Quaternion.Euler(axisCorrectionEuler);

        transform.rotation = axisCorrection * relativeRotation;
    }
}
