using System;
using System.Net;
using System.Net.Sockets;
using System.Text;


class Server
{
    static void Main()
    {
        Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        IPEndPoint localEP = new IPEndPoint(IPAddress.Any, 5000);
        server.Bind(localEP);

        Dictionary<string, string> recipes = new Dictionary<string, string>()
        {
            {"Банан", "Банановий смузі"},
            {"Яблука", "Яблучний пиріг"},
            {"Гречка", "Гречка з маслом"},
            {"Хліб", "Тост з сиром"},
            {"Помідор", "Овочевий салат"}
        };

        byte[] buffer = new byte[1024];

        while (true)
        {
            EndPoint ClientEndPoint = new IPEndPoint(IPAddress.Any, 0);
            int size = server.ReceiveFrom(buffer, ref ClientEndPoint);
            string request = Encoding.UTF8.GetString(buffer, 0, size);
            string response = "Такого пецепту нема";

            foreach (var recipe in recipes)
            {
                if (request.Contains(recipe.Key))
                {
                    response = recipe.Value;
                    break;
                }
            }

            byte[] data = Encoding.UTF8.GetBytes(response);
            server.SendTo(data, ClientEndPoint);
        }
    }
}