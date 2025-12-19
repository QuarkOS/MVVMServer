# MVVM Network Server & Client

A comprehensive WPF application designed to demonstrate and implement various network communication protocols using the MVVM pattern.

## Features

- **TCP Server & Client**: Reliable, connection-oriented communication.
- **UDP Server & Client**: Connectionless, fast communication with logging.
- **HTTP Server**: Basic HTTP endpoint implementation.
- **MVVM Architecture**: Built with `CommunityToolkit.Mvvm` for clean separation of concerns.
- **Resource Management**: Implements `IDisposable` patterns (`using` blocks) for proper socket handling.
- **Thread Safety**: UI updates are handled through the Dispatcher to ensure stability during async operations.

## Technology Stack

- **Framework**: .NET 8.0 / WPF
- **MVVM Library**: CommunityToolkit.Mvvm
- **Language**: C#

## Getting Started

1. Clone the repository.
2. Open the solution in Visual Studio or VS Code.
3. Run `dotnet run` or press F5 in Visual Studio.

## Project Structure

- `ViewModel/`: Contains the logic for the different networking modes.
- `View/`: XAML definitions for the user interface.
- `MainViewModel.cs`: Handles navigation and view switching.
