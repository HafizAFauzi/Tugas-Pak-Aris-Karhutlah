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

    [Tooltip("Deadzone di sekitar 0 (m/s^2) agar pipa tidak bergetar saat sensor diam")]
    public float deadzone = 0.4f;

    [Tooltip("Balik arah rotasi kiri/kanan")]
    public bool invertX = false;

    [Tooltip("Kehalusan respons sensor (semakin besar semakin responsif)")]
    public float smoothing = 10f;

    /// <summary>Nilai X mentah terakhir dari sensor (m/s^2).</summary>
    public float RawX { get; private set; }

    /// <summary>Nilai ternormalisasi [-1, 1] yang sudah di-smooth (-1 = kanan, +1 = kiri).</summary>
    public float NormalizedX { get; private set; }

    /// <summary>True jika port serial berhasil dibuka.</summary>
    public bool IsConnected => serialPort != null && serialPort.IsOpen;

    private SerialPort serialPort;
    private Thread readThread;
    private volatile bool isRunning;
    private volatile float latestRawX;

    private void Start()
    {
        OpenPort();
    }

    private void Update()
    {
        RawX = latestRawX;

        float x = RawX;
        if (Mathf.Abs(x) < deadzone)
        {
            x = 0f;
        }

        float targetNorm = Mathf.Clamp(x / Mathf.Max(0.01f, maxAccelX), -1f, 1f);
        if (invertX)
        {
            targetNorm = -targetNorm;
        }

        NormalizedX = Mathf.Lerp(NormalizedX, targetNorm, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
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
                if (TryParseX(line, out float parsedX))
                {
                    latestRawX = parsedX;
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
    /// Mendukung format "X: 1.23 m/s^2 | Y: ..." maupun angka tunggal "1.23".
    /// </summary>
    private static bool TryParseX(string line, out float x)
    {
        x = 0f;
        if (string.IsNullOrWhiteSpace(line))
            return false;

        line = line.Trim();

        int xIndex = line.IndexOf("X:", StringComparison.OrdinalIgnoreCase);
        if (xIndex >= 0)
        {
            string afterX = line.Substring(xIndex + 2).Trim();
            int endIdx = afterX.IndexOf(' ');
            string numStr = endIdx > 0 ? afterX.Substring(0, endIdx) : afterX;
            return float.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out x);
        }

        return float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out x);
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
