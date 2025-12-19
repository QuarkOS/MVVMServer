using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace NetworkClientWpfCore.ViewModel
{
    public partial class TcpClientViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _ipAddress = "127.0.0.1";

        [ObservableProperty]
        private int _port = 8080;

        [ObservableProperty]
        private string _message = "Hello TCP";

        public ObservableCollection<string> ClientLog { get; } = new();

        [RelayCommand]
        private async Task SendMessage()
        {
            try
            {
                Log($"Connecting to {IpAddress}:{Port}...");

                using (var client = new TcpClient())
                {
                    await client.ConnectAsync(IpAddress, Port);
                    Log("Connected!");

                    using (var stream = client.GetStream())
                    {
                        byte[] data = Encoding.UTF8.GetBytes(Message);
                        await stream.WriteAsync(data, 0, data.Length);
                        Log($"Sent: {Message}");
                    }
                }
                Log("Disconnected.");
            }
            catch (Exception ex)
            {
                Log($"Error: {ex.Message}");
            }
        }

        private void Log(string message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                ClientLog.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
            });
        }
    }
}
