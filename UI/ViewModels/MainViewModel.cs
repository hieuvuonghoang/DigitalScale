using CommunityToolkit.Mvvm.Input;
using DigitalScale.Models;
using PlugInBase;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Ports;
using System.Text.RegularExpressions;

namespace DigitalScale.ViewModels
{
    public partial class MainViewModel :
        INotifyPropertyChanged,
        INotifyDataErrorInfo
    {
        private int _selectedCOM;
        private int _selectedDevice;

        private string _wssPort = _WSS_PORT;
        private const string _WSS_PORT = "7443";// Default

        private bool _canSelectDevice;
        private bool _canEnterPort;
        private bool _canStart;

        private readonly IEnumerable<IDigitalScaleCommand> _commands;

        public List<COM> COMs { get; }
        public List<Device> Devices { get; }

        public MainViewModel(IEnumerable<IDigitalScaleCommand> commands)
        {
            _commands = commands;
            #region Initial Port
            COMs = new List<COM>()
            {
                new (-1, "-- Please select a COM Port --"),
            };
            string[] ports = SerialPort.GetPortNames();
            foreach (string port in ports)
            {
                var match = Regex.Match(port, @"\d+");
                if (match.Success && int.TryParse(match.Value, out var numPort))
                {
                    COMs.Add(new(numPort, port));
                }
            }
            // Order by Id ASC
            COMs = COMs.OrderBy(it => it.Id).ToList();
            #endregion
            #region Initial Device
            Devices = new List<Device>()
            {
                new (-1, "-- Please select a Device --")
            };
            int deviceId = 1;
            foreach (var command in commands)
            {
                Devices.Add(new(deviceId++, command.Name, command));
            }
            #endregion
        }

        /// <summary>
        ///  Method that is executed when the command is invoked.
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanStart))]
        public Task StartService()
        {
            Debug.WriteLine("COM: {0}, Device: {1}, Port: {2}", _selectedCOM, _selectedDevice, WssPort);
            var device = Devices.Where(it => it.Id == _selectedDevice).FirstOrDefault();
            Debug.WriteLine("Qty: {0:N2}", device?.Command?.Invoke());
            return Task.CompletedTask;
        }

        public string WssPort
        {
            get { return _wssPort; }
            set
            {
                if (_wssPort != value)
                {
                    _wssPort = value;
                    // Trigger validation for the property
                    ValidateProperty(nameof(WssPort));
                    OnPropertyChanged(nameof(WssPort));
                }
            }
        }

        public bool CanStart
        {
            get
            {
                var canStartNow = !HasErrors && SelectedCOM > 0 && SelectedDevice > 0 && WssPort != null;
                if (canStartNow != _canStart)
                {
                    _canStart = canStartNow;
                }
                return _canStart;
            }
        }

        public int SelectedDevice
        {
            get => _selectedDevice;
            set
            {
                if (_selectedDevice == value)
                {
                    return;
                }
                _selectedDevice = value;
                if (_selectedDevice == 0)
                {
                    WssPort = _WSS_PORT;
                    OnPropertyChanged(nameof(WssPort));
                }
                OnPropertyChanged(nameof(SelectedDevice));
            }
        }

        public int SelectedCOM
        {
            get => _selectedCOM;
            set
            {
                if (_selectedCOM == value)
                {
                    return;
                }
                _selectedCOM = value;
                if (_selectedCOM == 0)
                {
                    SelectedDevice = 0;
                    OnPropertyChanged(nameof(SelectedDevice));
                }
                OnPropertyChanged(nameof(SelectedCOM));
            }
        }

        public bool CanEnterPort
        {
            get
            {
                var canEnterPortNow = SelectedDevice > 0;
                if (canEnterPortNow != _canEnterPort)
                {
                    _canEnterPort = canEnterPortNow;
                }
                return _canEnterPort;
            }
        }

        public bool CanSelectDevice
        {
            get
            {
                var canSelectDeviceNow = SelectedCOM > 0;
                if (canSelectDeviceNow != _canSelectDevice)
                {
                    _canSelectDevice = canSelectDeviceNow;
                }
                return _canSelectDevice;
            }
        }

        #region Implement INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        #region Implement INotifyDataErrorInfo
        public bool HasErrors => _errors.Any();

        private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            propertyName = propertyName ?? string.Empty;
            return _errors.ContainsKey(propertyName) ? _errors[propertyName] : Enumerable.Empty<string>();
        }

        private void ValidateProperty(string propertyName)
        {
            ClearErrors(propertyName); // Clear previous errors for this property

            if (propertyName == nameof(WssPort))
            {
                if (string.IsNullOrWhiteSpace(WssPort))
                {
                    AddError(propertyName, "Wss Port cannot be empty.");
                }
                else if (!int.TryParse(WssPort, out _))
                {
                    AddError(propertyName, "Please enter a valid number.");
                }
                // Add more validation rules here
            }
        }

        private void AddError(string propertyName, string errorMessage)
        {
            if (!_errors.ContainsKey(propertyName))
            {
                _errors[propertyName] = new List<string>();
            }
            _errors[propertyName].Add(errorMessage);
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        private void ClearErrors(string propertyName)
        {
            if (_errors.ContainsKey(propertyName))
            {
                _errors.Remove(propertyName);
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            }
        }
        #endregion
    }
}
