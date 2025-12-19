using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace NetworkClientWpfCore.ViewModel
{
    public partial class TcpServerViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _ipAddress = "127.0.0.1";

        [ObservableProperty]
        private int _port = 8080;

        [ObservableProperty]
        private bool _isListening;

        public ObservableCollection<string> ServerLog { get; } = new();

        private TcpListener? _listener;
        private CancellationTokenSource? _cts;

        [RelayCommand]
        private void ToggleServer()
        {
            if (IsListening)
            {
                StopServer();
            }
            else
            {
                StartServer();
            }
        }

        private void StartServer()
        {
            try
            {
                IPAddress ip;
                if (!IPAddress.TryParse(IpAddress, out ip))
                {
                    Log("Invalid IP Address.");
                    return;
                }

                _listener = new TcpListener(ip, Port);
                _listener.Start();
                IsListening = true;
                _cts = new CancellationTokenSource();

                Log($"Server started on {IpAddress}:{Port}");

                _ = RunServerLoopAsync(_cts.Token); // Warten auf den Task der zurückkommt
            }
            catch (Exception ex)
            {
                Log($"Error starting server: {ex.Message}");
                IsListening = false;
            }
        }

        private async Task RunServerLoopAsync(CancellationToken token)
        {
            while (IsListening && _listener != null && !token.IsCancellationRequested)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync(token);
                    Log($"Client connected: {client.Client.RemoteEndPoint}");
                    
                    _ = HandleClientAsync(client, token); 
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (SocketException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Log($"Accept error: {ex.GetType().Name} - {ex.Message}");
                    if (!IsListening) break; 
                }
            }
        }

        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            try
            {
                using (client)
                using (var stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead;

                    while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, token)) != 0)
                    {
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Log($"Received from {client.Client.RemoteEndPoint}: {message}");
                    }
                }
                Log("Client disconnected.");
            }
            catch (Exception ex)
            {
                Log($"Client error: {ex.Message}");
            }
        }

        private void StopServer()
        {
            _cts?.Cancel();
            _listener?.Stop();
            _listener = null;
            IsListening = false;
            Log("Server stopped.");
        }

        private void Log(string message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                ServerLog.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
            });
        }
    }
}
