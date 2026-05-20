using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace CompressionServer
{
    class Program
    {
        static TcpListener server;

        static void Main(string[] args)
        {
            int port = 9000;

            server = new TcpListener(IPAddress.Any,port);

            server.Start();

            Console.WriteLine("Server Started...");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();

                Console.WriteLine("Client Connected");

                Thread t =new Thread(() => HandleClient(client));

                t.Start();
            }
        }

        static void ReadFull(NetworkStream stream,byte[] buffer,long size)
        {
            long total = 0;

            while (total < size)
            {
                int read = stream.Read(buffer,(int)total,(int)(size - total));

                if (read <= 0)
                {
                    throw new Exception("Connection Closed");
                }

                total += read;
            }
        }
        static void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();

            try
            {

                byte[] nameSizeBytes = new byte[4];
                ReadFull(stream,nameSizeBytes,4);
                int nameSize = BitConverter.ToInt32(nameSizeBytes,0);
                byte[] nameBytes = new byte[nameSize];
                ReadFull(stream,nameBytes,nameSize);
                string fileName =Encoding.UTF8.GetString(nameBytes);
                Console.WriteLine("File Name: " + fileName);
                byte[] fileSizeBytes =new byte[8];
                ReadFull(stream,fileSizeBytes,8);
                long fileSize =BitConverter.ToInt64(fileSizeBytes,0);
                Console.WriteLine("File Size: " + fileSize);
                byte[] fileBytes = new byte[fileSize];
                ReadFull(stream,fileBytes,fileSize);
                Console.WriteLine("File Received: " + fileName );
                byte[] zipBytes;

                using (MemoryStream ms =new MemoryStream())
                
                {
                    using ( ZipArchive archive =new ZipArchive(ms,ZipArchiveMode.Create, true))
                    {
                        ZipArchiveEntry entry =archive.CreateEntry(fileName,CompressionLevel.Optimal);
                        using (Stream entryStream =entry.Open())
                        {
                            entryStream.Write(fileBytes,0,fileBytes.Length);
                        }
                    }

                    zipBytes = ms.ToArray();
                }

                Console.WriteLine("File Compressed");
                long zipSize = zipBytes.Length;
                byte[] zipSizeBytes = BitConverter.GetBytes(zipSize);
                stream.Write(zipSizeBytes,0, 8);
                stream.Write(zipBytes,0,zipBytes.Length);
                Console.WriteLine("Compressed File Sent: " +zipSize + " bytes");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            client.Close();

            Console.WriteLine("Client Disconnected");
        }
    }
}