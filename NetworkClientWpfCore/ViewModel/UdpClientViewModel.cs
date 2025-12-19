using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Net.Sockets;
using System.Text;

namespace NetworkClientWpfCore.ViewModel
{
    public partial class UdpClientViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _message = "";

        [ObservableProperty]
        private string _receiverAddress = "";

        [RelayCommand]
        private void SendMessage()
        {
            try 
            {
                if (string.IsNullOrWhiteSpace(ReceiverAddress) || !ReceiverAddress.Contains(":"))
                    return;

                string[] parts = ReceiverAddress.Split(':');
                if (parts.Length != 2) return;

                string ip = parts[0];
                int port;
                if (!int.TryParse(parts[1], out port)) return;

                using (var udp = new UdpClient())
                {
                    var data = Encoding.ASCII.GetBytes(Message + '\r');
                    udp.Send(data, data.Length, ip, port);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
