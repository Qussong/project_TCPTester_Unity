using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class TCP_Server : MonoBehaviour
{
    [Tooltip("")]
    [SerializeField] string ipAddress;
    [Tooltip("")]
    [SerializeField] int port;

    TcpListener server;
    bool isRunning;
    TcpClient connectedClient;
    NetworkStream stream;

    private void Awake()
    {
        if (null == ipAddress) Debug.LogError("IP 주소가 설정되지 않았습니다.");
    }

    private void Start()
    {
        StartServer();
    }

    public void StartServer()
    {
        // 서버 리스너 생성
        server = new TcpListener(IPAddress.Parse(ipAddress), port);
        // 서버 시작
        server.Start();
        // 서버 실행 상태 플래그 설정
        isRunning = true;
        // 로그 출력
        Debug.Log($"TCP 서버가 포트 {port}에서 실행 중...");
        // 비동기적으로 클라의 연결 수락 (대기시작)
        server.BeginAcceptTcpClient(OnClientConnected, null);
    }

    private void OnClientConnected(IAsyncResult result)
    {
        // 클라이언트 연결 수락 완료
        connectedClient = server.EndAcceptTcpClient(result);
        Debug.Log("클라이언트 연결됨!");
        // 클라이언트와 데이터 송수신할 네트워크 스트림 획득
        stream = connectedClient.GetStream();
        // 다음 클라이언트 연결도 계속 대기 (비동기)
        server.BeginAcceptTcpClient(OnClientConnected, null);
    }

    private void OnDestroy()
    {
        if(isRunning)
        {
            if (null != stream) stream.Close();
            if (null != connectedClient) connectedClient.Close();
            server.Stop();
            Debug.Log("TCP 서버 종료됨");
        }
    }

}
