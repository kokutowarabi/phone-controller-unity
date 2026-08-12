using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Concurrent;
using System.Globalization;

public class UDPPositionReceiver : MonoBehaviour
{
    [SerializeField] private int port = 5005;

    [SerializeField] private float positionScale = 5f;

    private UdpClient udp;
    private Thread receiveThread;
    private bool running;

    private readonly ConcurrentQueue<string> messages =
        new ConcurrentQueue<string>();

    private Vector3 startPosition;

    private PhoneController phoneController;

    void Start()
    {
        // MacのUnity Editor / Macアプリだけ
        if (!Application.isEditor &&
            Application.platform != RuntimePlatform.OSXPlayer)
        {
            return;
        }

        startPosition = transform.position;

        phoneController =
            GetComponent<PhoneController>();

        if (phoneController == null)
        {
            Debug.LogError(
                "PhoneControllerが同じGameObjectにありません。"
            );

            return;
        }

        udp = new UdpClient(port);

        running = true;

        receiveThread =
            new Thread(ReceiveLoop);

        receiveThread.IsBackground = true;

        receiveThread.Start();

        Debug.Log(
            $"UDP listening on port {port}"
        );
    }

    void ReceiveLoop()
    {
        IPEndPoint remote =
            new IPEndPoint(
                IPAddress.Any,
                0
            );

        while (running)
        {
            try
            {
                byte[] data =
                    udp.Receive(ref remote);

                string message =
                    Encoding.UTF8.GetString(data);

                messages.Enqueue(message);
            }
            catch
            {
                if (!running)
                    break;
            }
        }
    }

    void Update()
    {
        // 最新データまで処理
        while (
            messages.TryDequeue(
                out string message
            )
        )
        {
            ApplyMessage(message);
        }
    }

    void ApplyMessage(string message)
    {
        string[] values =
            message.Split(',');

        if (values.Length != 7)
            return;

        if (
            !TryParse(values[0], out float x) ||
            !TryParse(values[1], out float y) ||
            !TryParse(values[2], out float z) ||
            !TryParse(values[3], out float qx) ||
            !TryParse(values[4], out float qy) ||
            !TryParse(values[5], out float qz) ||
            !TryParse(values[6], out float qw)
        )
        {
            return;
        }


        // -------------------------
        // Position
        // -------------------------

        Vector3 phoneMovement =
            new Vector3(
                x,
                y,
                z
            );

        transform.position =
            startPosition +
            phoneMovement *
            positionScale;


        // -------------------------
        // Rotation
        // -------------------------

        Quaternion rawGyro =
            new Quaternion(
                qx,
                qy,
                qz,
                qw
            );

        // 自分ではRotationを変更しない。
        // PhoneControllerへ渡す。
        phoneController.SetRotation(
            rawGyro
        );
    }

    bool TryParse(
        string value,
        out float result
    )
    {
        return float.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out result
        );
    }

    void OnDestroy()
    {
        running = false;

        udp?.Close();

        if (
            receiveThread != null &&
            receiveThread.IsAlive
        )
        {
            receiveThread.Join(100);
        }
    }
}