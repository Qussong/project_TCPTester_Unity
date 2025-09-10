using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using TMPro;
using UnityEngine;

public class TCP_Receiver : MonoBehaviour
{
    [Tooltip("Server IP")]
    [SerializeField] string serverIP;
    [Tooltip("Port Number")]
    [SerializeField] string port;
    [SerializeField] TMP_Text checker;

    TcpClient client;       //
    NetworkStream stream;   //
    bool isRunnig;          //
    bool isDebug;

    private void Awake()
    {
        if (null == serverIP) Debug.LogError("Server IP not set.");
        if (null == port) Debug.LogError("Port not set.");
        isDebug = false;
    }

    void Start()
    {
        //StartClient();
    }

    public void StartClient()
    {
        try
        {
            Debug.Log("TCP 서버 접속 시도...");
            // TCP 객체 생성
            client = new TcpClient(serverIP, int.Parse(port));
            // 네트워크 스트림 가져오기
            stream = client?.GetStream();
            isRunnig = true;
            Debug.Log("TCP 서버 접속 완료");
            checker.text = "TCP Connected";
        }
        catch (Exception e)
        {
            Debug.LogError($"Error : {e.Message}");
        }
    }

    private void OnAppplicationQuit()
    {
        // 1. 코루틴 정지
        isRunnig = false;
        // 2. 스트림 닫기
        if (null != stream) stream.Close();
        // 3. 클라이언트 닫기
        if (null != client) client.Close();
    }

}
