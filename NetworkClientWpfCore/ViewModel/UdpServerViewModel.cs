using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace NetworkClientWpfCore.ViewModel
{
    public partial class UdpServerViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _ipAddress = "127.0.0.1";

        [ObservableProperty]
        private int _port = 5555;

        [ObservableProperty]
        private bool _isListening;

        public ObservableCollection<string> ReceivedMessages { get; } = new();

        private UdpClient? _udpListener;

        [RelayCommand]
        private void ToggleServer()
        {
            if (IsListening)
            {
                StopServer();
            }
            else
            {
                _ = StartServerAsync();
            }
        }

        private async Task StartServerAsync()
        {
            try
            {
                IPAddress ip;
                if (!IPAddress.TryParse(IpAddress, out ip))
                {
                    ReceivedMessages.Add($"[{DateTime.Now}] Invalid IP Address.");
                    return;
                }

                _udpListener = new UdpClient(new IPEndPoint(ip, Port));
                IsListening = true;
                ReceivedMessages.Add($"[{DateTime.Now}] Server started on {IpAddress}:{Port}");

                while (IsListening && _udpListener != null)
                {
                    try
                    {
                        var result = await _udpListener.ReceiveAsync();
                        string message = Encoding.UTF8.GetString(result.Buffer);
                        string sender = result.RemoteEndPoint.ToString();

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            ReceivedMessages.Insert(0, $"[{DateTime.Now}] From {sender}: {message}");
                        });
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            ReceivedMessages.Add($"[{DateTime.Now}] Error receiving: {ex.Message}");
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                ReceivedMessages.Add($"[{DateTime.Now}] Error starting server: {ex.Message}");
                IsListening = false;
            }
        }

        private void StopServer()
        {
            try
            {
                _udpListener?.Close();
                _udpListener = null;
                IsListening = false;
                ReceivedMessages.Add($"[{DateTime.Now}] Server stopped.");
            }
            catch (Exception ex)
            {
                ReceivedMessages.Add($"[{DateTime.Now}] Error stopping: {ex.Message}");
            }
        }
    }
}
