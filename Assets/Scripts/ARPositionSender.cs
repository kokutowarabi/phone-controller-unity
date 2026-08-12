using UnityEngine;
using System.Net.Sockets;
using System.Text;
using System.Globalization;

public class ARPositionSender : MonoBehaviour
{
    [SerializeField] private string macIp = "192.168.40.10";
    [SerializeField] private int port = 5005;

    private UdpClient udp;

    private Vector3 startPosition;
    private bool initialized = false;

    void Start()
    {
        // iPhone実機でのみ動かす
        if (Application.platform != RuntimePlatform.IPhonePlayer)
            return;

        udp = new UdpClient();

        // ARKitが少し安定してから原点を保存
        Invoke(nameof(Initialize), 1f);
    }

    void Initialize()
    {
        startPosition = transform.position;
        initialized = true;

        Debug.Log($"AR origin: {startPosition}");
    }

    void LateUpdate()
    {
        if (!initialized || udp == null)
            return;

        // -------------------------
        // Position
        // AR FoundationのMain Camera
        // -------------------------

        Vector3 position =
            transform.position - startPosition;


        // -------------------------
        // Rotation
        // ARKitが更新したMain Cameraの姿勢。
        // Positionと同じ座標系なので、開始時との差分としてMacへ送る。
        // -------------------------

        Quaternion q =
            transform.rotation;


        // -------------------------
        // Position + Rotation送信
        // -------------------------

        string message = string.Format(
            CultureInfo.InvariantCulture,
            "{0},{1},{2},{3},{4},{5},{6}",
            position.x,
            position.y,
            position.z,
            q.x,
            q.y,
            q.z,
            q.w
        );

        byte[] data =
            Encoding.UTF8.GetBytes(message);

        udp.Send(
            data,
            data.Length,
            macIp,
            port
        );
    }

    void OnDestroy()
    {
        udp?.Close();
    }
}
