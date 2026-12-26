using FluentFTP;
using System;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace MyFtpClient;

internal class Program
{
    private static async Task Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        const string host = "127.0.0.1";
        const string username = "AlexIvanenko";
        const string password = "123";
        const string remotePath = "/example.txt";

        string localPath = Path.Combine(AppContext.BaseDirectory, "example.txt");

        Console.Write("Enter the text to upload: ");
        string? text = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Please enter some text.");
            return;
        }

        try
        {
            await File.WriteAllTextAsync(localPath, text, new UTF8Encoding(false));

            using var client = new AsyncFtpClient(
                host, new NetworkCredential(username, password));

            Console.WriteLine("Connecting to the FTP server...");
            await client.Connect();

            FtpStatus status = await client.UploadFile(
                localPath,
                remotePath,
                FtpRemoteExists.Overwrite);

            if (status == FtpStatus.Success)
            {
                Console.WriteLine($"Upload successful: {remotePath}");
            }
            else
            {
                Console.WriteLine($"Upload result: {status}");
            }

            await client.Disconnect();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}