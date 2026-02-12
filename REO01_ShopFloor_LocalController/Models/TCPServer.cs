using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;

class TCPServer
{
    public static void Start()
    {
        int port = 5000; // 設定伺服器監聽的端口
        TcpListener server = new TcpListener(IPAddress.Any, port);
        server.Start();
        Console.WriteLine("伺服器已啟動，等待客戶端連線...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("客戶端已連線");
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string requestJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"收到請求: {requestJson}");

            try
            {
                var request = JsonConvert.DeserializeObject<Request>(requestJson);

                if (request == null || string.IsNullOrWhiteSpace(request.QuerySN))
                {
                    throw new Exception("無效的請求格式");
                }

                string result = ClassifySN(request.QuerySN);

                var response = new Response { Result = result };
                string responseJson = JsonConvert.SerializeObject(response);
                byte[] responseData = Encoding.UTF8.GetBytes(responseJson);
                stream.Write(responseData, 0, responseData.Length);
                Console.WriteLine($"回應: {responseJson}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"錯誤: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }
    }

    static string ClassifySN(string sn)
    {
        if (string.IsNullOrWhiteSpace(sn)) return "INVALID";
        if (sn.StartsWith("C")) return "CELL";
        if (sn.StartsWith("P")) return "PCBA";
        return "invalid";
    }
}

class Request
{
    public string QuerySN { get; set; }
}

class Response
{
    public string QuerySN { get; set; }
    public string Result { get; set; }
}
