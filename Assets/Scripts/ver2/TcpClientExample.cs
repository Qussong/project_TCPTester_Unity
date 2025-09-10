using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace GH
{
    public class TcpClientExample : MonoBehaviour
    {
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        bool isRunning;

        private string ipAddress;
        private string portNum;

        [SerializeField] TMP_InputField inputIPAddress;
        [SerializeField] TMP_InputField inputPortNum;
        [SerializeField] Image imageState; 

        private void Start()
        {
            isRunning = true;
            if (null == inputIPAddress) Debug.LogWarning("IP Adress 의 input field 객체가 배정되지 않았습니다.");
            if (null == inputIPAddress) Debug.LogWarning("Port Num 의 input field 객체가 배정되지 않았습니다.");
            if (null == imageState) Debug.LogWarning("Client 의 상태를 나타내는 Image 객체가 배정되지 않았습니다.");
        }

        public void ClickConnetToServer()
        {
            ipAddress = inputIPAddress.text;
            portNum = inputPortNum.text;

            // 입력값 확인
            if (string.IsNullOrEmpty(ipAddress) || string.IsNullOrEmpty(portNum))
                return;
            ConnectToServer(ipAddress, int.Parse(portNum));
        }

        private void ConnectToServer(string ip, int port)
        {
            try
            {
                client = new TcpClient(ip, port);
                stream = client.GetStream();
                Debug.Log("Connected to server successfully!");
                imageState.color = Color.green;

                // Test
                Debug.Log($"Local : {client.Client.LocalEndPoint}");
                Debug.Log($"Remote : {client.Client.RemoteEndPoint}");

                // 데이터 수신 전용 스레드 시작
                receiveThread = new Thread(ReceiveData);
                receiveThread.Start();

                // 접속 직후 서버에 메세지 보내기
                SendData("Hello, Server!");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Failed to connect to server : {e.Message}");
                imageState.color = Color.red;
            }
        }

        private void ReceiveData()
        {
            while (isRunning)
            {
                try
                {
                    byte[] buffer = new byte[1024];
                    while (true)
                    {
                        int bytes = stream.Read(buffer, 0, buffer.Length);
                        if (bytes == 0) continue;
                        string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                        Debug.Log($"Sever msg : {msg}");
                    }
                }
                catch
                {
                    Debug.Log("Server disconnected.");
                }
            }
        }

        public void SendData(string msg)
        {
            if (null == stream) return;
            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);
            Debug.Log($"Send Msg : {msg}");
        }

        private void OnApplicationQuit()
        {
            stream?.Close();
            client?.Close();
            //receiveThread?.Abort();   // ThreadAbortException 유발
            isRunning = false;
        }
    }
}
