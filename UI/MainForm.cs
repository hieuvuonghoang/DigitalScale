using DigitalScale.Models;
using DigitalScale.ViewModels;
using PlugInBase;
using System.Windows.Input;

namespace DigitalScale
{
    public partial class MainForm : Form
    {
        private readonly MainViewModel _viewModel;
        private readonly BindingSource _viewModelBindingSource;
        private readonly ErrorProvider _errorProvider;

        public MainForm(IEnumerable<IDigitalScaleCommand> commands)
        {
            InitializeComponent();
            _viewModel = new MainViewModel(commands);
            _viewModelBindingSource = new BindingSource();
            _viewModelBindingSource.DataSource = _viewModel;
            _errorProvider = new ErrorProvider();
            _viewModel.ErrorsChanged += _viewModel_ErrorsChanged;
        }

        private void _viewModel_ErrorsChanged(object? sender, System.ComponentModel.DataErrorsChangedEventArgs e)
        {
            var errors = _viewModel.GetErrors(e.PropertyName)?.Cast<string>().ToList();
            if (e.PropertyName == nameof(_viewModel.WssPort))
            {
                if (errors != null && errors.Any())
                {
                    _errorProvider.SetError(textBoxPort, string.Join(Environment.NewLine, errors));
                }
                else
                {
                    _errorProvider.SetError(textBoxPort, "");
                }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // COM
            comboBoxCom.DataSource = _viewModel.COMs;
            comboBoxCom.DisplayMember = nameof(COM.Name);
            comboBoxCom.DataBindings.Add(nameof(comboBoxCom.SelectedIndex), _viewModel, nameof(_viewModel.SelectedCOM), false, DataSourceUpdateMode.OnPropertyChanged);
            // Device
            comboBoxDevice.DataSource = _viewModel.Devices;
            comboBoxDevice.DisplayMember = nameof(Device.Name);
            comboBoxDevice.DataBindings.Add(nameof(comboBoxDevice.SelectedIndex), _viewModel, nameof(_viewModel.SelectedDevice), false, DataSourceUpdateMode.OnPropertyChanged);
            comboBoxDevice.DataBindings.Add(nameof(comboBoxDevice.Enabled), _viewModelBindingSource, nameof(_viewModel.CanSelectDevice), false, DataSourceUpdateMode.OnPropertyChanged);
            // Port
            textBoxPort.DataBindings.Add(nameof(textBoxPort.Text), _viewModelBindingSource, nameof(_viewModel.WssPort), true, DataSourceUpdateMode.OnPropertyChanged);
            textBoxPort.DataBindings.Add(nameof(textBoxPort.Enabled), _viewModelBindingSource, nameof(_viewModel.CanEnterPort), false, DataSourceUpdateMode.OnPropertyChanged);
            // Btn
            btnStart.DataBindings.Add(nameof(btnStart.Command), _viewModelBindingSource, nameof(_viewModel.StartServiceCommand), true);
            btnStart.DataBindings.Add(nameof(btnStart.Enabled), _viewModelBindingSource, nameof(_viewModel.CanStart), true, DataSourceUpdateMode.OnPropertyChanged);
        }
    }
}
