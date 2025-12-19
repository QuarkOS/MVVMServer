using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using RelayCommand = CommunityToolkit.Mvvm.Input.RelayCommand;

namespace NetworkClientWpfCore.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private object _currentView;

        public HomeViewModel HomeVM { get; } = new();
        public UdpClientViewModel UdpClientVM { get; } = new();
        public UdpServerViewModel UdpServerVM { get; } = new();
        public TcpClientViewModel TcpClientVM { get; } = new();
        public TcpServerViewModel TcpServerVM { get; } = new();
        public HttpServerViewModel HttpServerVM { get; } = new();

        public IRelayCommand HomeViewCommand { get; }
        public IRelayCommand UdpClientViewCommand { get; }
        public IRelayCommand UdpServerViewCommand { get; }
        public IRelayCommand TcpClientViewCommand { get; }
        public IRelayCommand TcpServerViewCommand { get; }
        public IRelayCommand HttpServerViewCommand { get; }
        public IRelayCommand CloseAppCommand { get; }

        public MainViewModel()
        {
            CurrentView = HomeVM;

            HomeViewCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => CurrentView = HomeVM);
            UdpClientViewCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => CurrentView = UdpClientVM);
            UdpServerViewCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => CurrentView = UdpServerVM);
            TcpClientViewCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => CurrentView = TcpClientVM);
            TcpServerViewCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => CurrentView = TcpServerVM);
            HttpServerViewCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => CurrentView = HttpServerVM);
            
            CloseAppCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(() => Application.Current.Shutdown());
        }
    }
}
