using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO.Ports;
using System.Globalization;

public class ArduinoController : MonoBehaviour
{
    SerialPort serial = new SerialPort("COM3", 9600);
    public Rigidbody rb;

    public Transform MainCamera;
    [SerializeField] private float speed = 1.60f;

    [SerializeField] private bool SwapXY = false;
    [SerializeField] private bool BackForwardReverse = false;
    [SerializeField] private bool BackLeftRight = false;

    [SerializeField] private float FixedPointX = 0.54f;
    [SerializeField] private float FixedPointY = 0.70f;

    [SerializeField] private float Deadzone = 0.5f;

    private float currentRawX = 0f;
    private float currentRawY = 0f;

    // Start is called before the first frame update
    void Start()
    {
        serial.Open();
        serial.ReadTimeout = 100;

        FixedPointX = PlayerPrefs.GetFloat("FixedPointX", FixedPointX);
        FixedPointY = PlayerPrefs.GetFloat("FixedPointY", FixedPointY);
        SwapXY = PlayerPrefs.GetInt("SwapXY",  SwapXY ? 1 : 0) == 1;

    }

    // Update is called once per frame
    void Update()
    {
        if (serial.IsOpen)
        {
            // Debug.Log("berhasil terbuka");
            try
            {
                string data = serial.ReadLine();
                if (string.IsNullOrEmpty(data)) return;
                string[] splitData = data.Split(',');

                if (splitData.Length == 2)
                {
                    // === [TIPS KALIBRASI] ===
                    // Kalau lihat log ini di Console:
                    // Misal yang sering muncul terus-terusan: 0.60 dan -0.04
                    // Berarti itu adalah titik diam sensor kamu (FixedPoint)!
                    // Debug.Log("Sensor X Mentah: " + splitData[0]);
                    //Debug.Log("Sensor Y Mentah: " + splitData[1]); 

                    float readX = float.Parse(splitData[0].Trim(), CultureInfo.InvariantCulture);
                    float readY = float.Parse(splitData[1].Trim(), CultureInfo.InvariantCulture);

                    currentRawX = readX;
                    currentRawY = readY;

                    // Menukar sumbu jika SwapXY diaktifkan dari inspector
                    float GerakX = SwapXY ? readY : readX;
                    float GerakY = SwapXY ? readX : readY;

                    // Kurangi dengan nilai kalibrasi (Titik Diam)
                    GerakX = GerakX - FixedPointX;
                    GerakY = GerakY - FixedPointY;

                    if (BackLeftRight) GerakX = -GerakX;
                    if (BackForwardReverse) GerakY = -GerakY;

                    // Menggunakan Variabel Deadzone yang bisa diatur dari Unity
                    if (Mathf.Abs(GerakX) < Deadzone) GerakX = 0;
                    if (Mathf.Abs(GerakY) < Deadzone) GerakY = 0;

                    if (MainCamera != null)
                    {
                        Vector3 Front = MainCamera.forward;
                        Vector3 Right = MainCamera.right;
                        Front.y = 0;
                        Right.y = 0;

                        Front.Normalize();
                        Right.Normalize();

                        Vector3 Movement = (Front * GerakY) + (Right * GerakX);
                        rb.AddForce(Movement * speed);
                    }
                }


            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Data Arduino kacau: " + e.Message);
                Debug.LogWarning("Menunggu sinkronisasi data Arduino...");
            }
        }
    }

    void OnApplicationQuit()
    {
        if (serial != null && serial.IsOpen)
        {
            serial.Close();
        }
    }

    public void Recalibrate()
    {
        FixedPointX = currentRawX;
        FixedPointY = currentRawY;

        PlayerPrefs.SetFloat("FixedPointX",  FixedPointX);
        PlayerPrefs.SetFloat("FixedPointY", FixedPointY);
        PlayerPrefs.Save();

        Debug.Log("Kalibrasi berhasil X: " + FixedPointX + "| Y: " + FixedPointY);
    }

    public void SetSwapXY(bool isSwapped)
    {
        SwapXY = isSwapped;

        PlayerPrefs.SetInt("SwapXY", isSwapped ? 1 : 0);
        PlayerPrefs.Save();
    }
}