
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        IPEndPoint serverEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5000);

        while (true)
        {
            Console.Write("Інгридієнти які у вас є: ");
            string input = Console.ReadLine();
            if (input == "exit")
            {
                break;
            }

            byte[] data = Encoding.UTF8.GetBytes(input);
            client.SendTo(data, serverEP);
            byte[] buffer = new byte[1024];
            EndPoint ServerEndPoint = new IPEndPoint(IPAddress.Any, 0);
            int size = client.ReceiveFrom(buffer, ref ServerEndPoint);
            string response = Encoding.UTF8.GetString(buffer, 0, size);
            Console.WriteLine("Рецепт який ви можете приготувати: " + response);
        }
    }
}
