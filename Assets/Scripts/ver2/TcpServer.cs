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
    public class TcpServer : MonoBehaviour
    {
        private TcpListener server;
        private TcpClient client;
        private NetworkStream stream;
        private Thread serverThread;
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

        public void ClickStartServer()
        {
            ipAddress = inputIPAddress.text;
            portNum = inputPortNum.text;

            if (string.IsNullOrEmpty(ipAddress) || string.IsNullOrEmpty(portNum))
                return;

            // 서버 실행
            serverThread = new Thread(StartServer);
            serverThread.Start();
            imageState.color = Color.green;
        }

        private void StartServer()
        {
            while (isRunning)
            {
                try
                {
                    server = new TcpListener(IPAddress.Parse(ipAddress), int.Parse(portNum));
                    //server = new TcpListener(IPAddress.Any, 5000);
                    server.Start();
                    Debug.Log("서버 시작, 클라이언트 접속 대기 중...");

                    client = server.AcceptTcpClient();  // 3-way handshake 내부적으로 처리됨
                    Debug.Log("클라이언트 접속 완료!");

                    stream = client.GetStream();

                    // 클라의 데이터를 송신하고 응답
                    GetAndSendData();

                }
                catch (Exception e)
                {
                    if (!isRunning)
                    {
                        Debug.Log("수신 종료 (정상 종료)");
                    }
                    else
                    {
                        Debug.LogError($"서버 오류 : {e.Message}");
                    }
                }
            }
        }

        private void GetAndSendData()
        {
            if (null == stream) return;
            byte[] buffer = new byte[1024];

            // 데이터 수신 루프
            while (null != stream)
            {
                if (false == stream.CanRead) continue;
                int byteRead = stream.Read(buffer, 0, buffer.Length);

                if (byteRead == 0) continue;
                string msg = Encoding.UTF8.GetString(buffer, 0, byteRead);
                Debug.Log($"클라이언트 메세지 : {msg}");

                // 클라이언트에 응답 보내기
                if (false == stream.CanWrite) continue;
                string response = "서버 응답 : 잘 받았음!";
                byte[] data = Encoding.UTF8.GetBytes(response);
                stream.Write(data, 0, data.Length);
            }
        }


        private void OnApplicationQuit()
        {
            stream?.Close();
            client?.Close();
            server?.Stop();
            //serverThread?.Abort();  // ThreadAbortException 유발
            isRunning = false;
        }

    }
}

