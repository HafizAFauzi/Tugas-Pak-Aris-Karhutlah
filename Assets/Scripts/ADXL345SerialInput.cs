using System;
using System.Globalization;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

/// <summary>
/// Membaca data sumbu X sensor ADXL345 dari Arduino melalui Serial Port
/// dan menerjemahkannya menjadi nilai normalisasi [-1, 1] untuk rotasi pipa air.
/// </summary>
public class ADXL345SerialInput : MonoBehaviour
{
    [Header("Serial Port Settings")]
    [Tooltip("Nama port serial (Linux: /dev/ttyUSB0 atau /dev/ttyACM0, Windows: COM3)")]
    public string portName = "/dev/ttyUSB0";
    public int baudRate = 115200;

    [Header("Sensor Mapping Settings")]
    [Tooltip("Rentang maksimum nilai X (m/s^2) untuk rotasi penuh, misal 9.8 m/s^2 (~1g)")]
    public float maxAccelX = 9.8f;

    [Tooltip("Rentang maksimum nilai Y (m/s^2) untuk gerak maju-mundur penuh, misal 9.8 m/s^2 (~1g)")]
    public float maxAccelY = 9.8f;

    [Tooltip("Deadzone di sekitar 0 (m/s^2) agar pipa tidak bergetar saat sensor diam")]
    public float deadzone = 0.4f;

    [Tooltip("Balik arah rotasi kiri/kanan")]
    public bool invertX = false;

    [Tooltip("Balik arah gerak maju/mundur")]
    public bool invertY = false;

    [Tooltip("Waktu smooth damping (detik); semakin besar semakin halus/lambat")]
    public float smoothTime = 0.12f;

    /// <summary>Nilai X mentah terakhir dari sensor (m/s^2).</summary>
    public float RawX { get; private set; }

    /// <summary>Nilai Y mentah terakhir dari sensor (m/s^2).</summary>
    public float RawY { get; private set; }

    /// <summary>Nilai X ternormalisasi [-1, 1] yang sudah di-smooth (-1 = kanan, +1 = kiri).</summary>
    public float NormalizedX { get; private set; }

    /// <summary>Nilai Y ternormalisasi [-1, 1] yang sudah di-smooth (-1 = mundur/bawah, +1 = maju/atas).</summary>
    public float NormalizedY { get; private set; }

    /// <summary>True jika port serial berhasil dibuka.</summary>
    public bool IsConnected => serialPort != null && serialPort.IsOpen;

    private SerialPort serialPort;
    private Thread readThread;
    private volatile bool isRunning;
    private volatile float latestRawX;
    private volatile float latestRawY;
    private float velocityX;
    private float velocityY;

    private void Start()
    {
        OpenPort();
    }

    private void Update()
    {
        RawX = latestRawX;
        RawY = latestRawY;

        float x = Mathf.Abs(RawX) < deadzone ? 0f : RawX;
        float y = Mathf.Abs(RawY) < deadzone ? 0f : RawY;

        float targetNormX = Mathf.Clamp(x / Mathf.Max(0.01f, maxAccelX), -1f, 1f);
        if (invertX) targetNormX = -targetNormX;

        float targetNormY = Mathf.Clamp(y / Mathf.Max(0.01f, maxAccelY), -1f, 1f);
        if (invertY) targetNormY = -targetNormY;

        NormalizedX = Mathf.SmoothDamp(NormalizedX, targetNormX, ref velocityX, smoothTime);
        NormalizedY = Mathf.SmoothDamp(NormalizedY, targetNormY, ref velocityY, smoothTime);
    }

    public void OpenPort()
    {
        ClosePort();

        try
        {
            serialPort = new SerialPort(portName, baudRate)
            {
                ReadTimeout = 100,
                NewLine = "\n"
            };
            serialPort.Open();

            isRunning = true;
            readThread = new Thread(ReadLoop) { IsBackground = true };
            readThread.Start();
            Debug.Log($"[ADXL345] Terhubung ke {portName} @ {baudRate}");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[ADXL345] Gagal membuka {portName}: {e.Message}");
        }
    }

    private void ReadLoop()
    {
        while (isRunning && serialPort != null && serialPort.IsOpen)
        {
            try
            {
                string line = serialPort.ReadLine();
                if (TryParseAxis(line, "X:", out float parsedX))
                {
                    latestRawX = parsedX;
                }
                if (TryParseAxis(line, "Y:", out float parsedY))
                {
                    latestRawY = parsedY;
                }
            }
            catch (TimeoutException)
            {
                // Normal saat menunggu data berikutnya
            }
            catch (Exception)
            {
                if (isRunning)
                {
                    Thread.Sleep(50);
                }
            }
        }
    }

    /// <summary>
    /// Mendukung format "X: 1.23 m/s^2 | Y: 4.56 m/s^2 | ..." maupun angka tunggal "1.23".
    /// </summary>
    private static bool TryParseAxis(string line, string label, out float val)
    {
        val = 0f;
        if (string.IsNullOrWhiteSpace(line))
            return false;

        line = line.Trim();

        int idx = line.IndexOf(label, StringComparison.OrdinalIgnoreCase);
        if (idx >= 0)
        {
            string after = line.Substring(idx + label.Length).Trim();
            int endIdx = after.IndexOf(' ');
            string numStr = endIdx > 0 ? after.Substring(0, endIdx) : after;
            return float.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out val);
        }

        if (label == "X:")
            return float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out val);

        return false;
    }

    public void ClosePort()
    {
        isRunning = false;

        if (readThread != null && readThread.IsAlive)
        {
            readThread.Join(200);
            readThread = null;
        }

        if (serialPort != null)
        {
            if (serialPort.IsOpen)
                serialPort.Close();
            serialPort.Dispose();
            serialPort = null;
        }
    }

    private void OnDestroy()
    {
        ClosePort();
    }

    private void OnApplicationQuit()
    {
        ClosePort();
    }
}
