using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using System.Windows.Threading;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;

namespace RoboCopyApp
{
    public class FileItem
    {
        public string Status { get; set; } = string.Empty;
        public string Filename { get; set; } = string.Empty;
    }

    public partial class MainWindow : Window
    {
        private AppSettings _settings;
        private TransferEngine _engine;
        private DispatcherTimer _uiTimer;
        private TransferProgressEventArgs? _latestProgress;
        
        public ObservableCollection<FileItem> FileProgressList { get; set; } = new ObservableCollection<FileItem>();
        private List<double> _speedSamples = new List<double>();
        private System.Windows.Forms.NotifyIcon _notifyIcon;
        private bool _isTransferring = false;
        private bool _isPaused = false;

        public MainWindow()
        {
            InitializeComponent();
            
            _settings = SettingsManager.LoadSettings();
            txtThreads.Text = _settings.ThreadCount.ToString();
            chkVerify.IsChecked = _settings.VerifyChecksums;
            cmbMode.SelectedIndex = (int)_settings.DefaultMode;

            lstProgress.ItemsSource = FileProgressList;

            _engine = new TransferEngine();
            _engine.LogMessage += Engine_LogMessage;
            _engine.ProgressChanged += Engine_ProgressChanged;

            _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
            _uiTimer.Tick += UiTimer_Tick;

            // Setup System Tray Icon
            _notifyIcon = new System.Windows.Forms.NotifyIcon();
            var exePath = System.Environment.ProcessPath;
            if (!string.IsNullOrEmpty(exePath))
            {
                _notifyIcon.Icon = System.Drawing.Icon.ExtractAssociatedIcon(exePath);
            }
            _notifyIcon.Text = "VelocityFS";
            _notifyIcon.Visible = true;
            _notifyIcon.DoubleClick += (s, e) => 
            {
                this.Show();
                this.WindowState = WindowState.Normal;
            };
        }

        protected override void OnStateChanged(EventArgs e)
        {
            if (WindowState == WindowState.Minimized && _isTransferring)
            {
                this.Hide(); // Minimize to tray
                _notifyIcon.ShowBalloonTip(2000, "VelocityFS", "Transfer running in background.", System.Windows.Forms.ToolTipIcon.Info);
            }
            base.OnStateChanged(e);
        }

        protected override void OnClosed(EventArgs e)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            base.OnClosed(e);
        }

        private void Engine_LogMessage(object? sender, string e)
        {
            Dispatcher.InvokeAsync(() =>
            {
                txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {e}\n");
                txtLog.ScrollToEnd();

                if (e.StartsWith("Success: "))
                {
                    var file = e.Substring(9);
                    var filename = Path.GetFileName(file);
                    if (FileProgressList.Count > 100) FileProgressList.RemoveAt(0);
                    FileProgressList.Add(new FileItem { Status = "✓ Success", Filename = filename });
                    lstProgress.ScrollIntoView(FileProgressList.Last());
                }
                else if (e.StartsWith("Failed: "))
                {
                    var filePart = e.Substring(8);
                    int errorIdx = filePart.IndexOf(". Error:");
                    if (errorIdx > 0) filePart = filePart.Substring(0, errorIdx);
                    var filename = Path.GetFileName(filePart);
                    
                    if (FileProgressList.Count > 100) FileProgressList.RemoveAt(0);
                    FileProgressList.Add(new FileItem { Status = "✗ Failed", Filename = filename });
                    lstProgress.ScrollIntoView(FileProgressList.Last());
                }
            });
        }

        private void Engine_ProgressChanged(object? sender, TransferProgressEventArgs e)
        {
            _latestProgress = e;
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            if (_latestProgress == null) return;
            var p = _latestProgress;
            
            double pct = p.TotalBytes == 0 ? (p.IsScanning ? 0 : 100) : (double)p.TotalBytesTransferred / p.TotalBytes * 100;
            progressBar.Value = pct;
            lblPercentage.Text = $"{pct:F1}%";
            lblTransferred.Text = $"{FormatBytes(p.TotalBytesTransferred)} / {FormatBytes(p.TotalBytes)}";

            if (pct >= 100 && p.FilesCompleted < p.TotalFiles && !p.IsScanning)
            {
                lblStatus.Text = $"Finishing up... ({p.FilesCompleted}/{p.TotalFiles} files)";
                lblSpeed.Text = "-";
                lblEta.Text = "00:00:00";
                UpdateSparkline(0);
            }
            else
            {
                lblSpeed.Text = FormatBytes(p.SpeedBytesPerSecond) + "/s";
                lblEta.Text = p.EstimatedTimeRemaining.ToString(@"hh\:mm\:ss");
                UpdateSparkline(p.SpeedBytesPerSecond);

                if (p.IsScanning)
                    lblStatus.Text = "Scanning directories...";
                else if (_isPaused)
                    lblStatus.Text = $"Paused... ({p.FilesCompleted}/{p.TotalFiles} files)";
                else
                    lblStatus.Text = $"Transferring... ({p.FilesCompleted}/{p.TotalFiles} files)";
            }
            
            _notifyIcon.Text = $"VelocityFS: {pct:F0}% ({lblSpeed.Text})";
        }

        private void UpdateSparkline(double currentSpeed)
        {
            _speedSamples.Add(currentSpeed);
            if (_speedSamples.Count > 75) _speedSamples.RemoveAt(0); // 75 points * 2 pixels = 150px width

            var maxSpeed = _speedSamples.Max();
            if (maxSpeed == 0) maxSpeed = 1;

            var points = new PointCollection();
            double xStep = 150.0 / 75.0; // Graph is 150px wide
            double height = 40.0;        // Graph is 40px high

            for (int i = 0; i < _speedSamples.Count; i++)
            {
                double x = i * xStep;
                double normalizedY = _speedSamples[i] / maxSpeed;
                double y = height - (normalizedY * height);
                // Ensure it doesn't clip out completely
                if (y >= height) y = height - 1; 
                points.Add(new System.Windows.Point(x, y));
            }
            sparklineGraph.Points = points;
        }

        private void BtnBrowseSource_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog { Title = "Select Source Directory" };
            if (dialog.ShowDialog() == true) txtSource.Text = dialog.FolderName;
        }

        private void BtnBrowseDest_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog { Title = "Select Destination Directory" };
            if (dialog.ShowDialog() == true) txtDest.Text = dialog.FolderName;
        }

        private void TxtPath_DragEnter(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop)) e.Effects = System.Windows.DragDropEffects.Copy;
        }

        private void TxtSource_Drop(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetData(System.Windows.DataFormats.FileDrop) is string[] files && files.Length > 0) txtSource.Text = files[0];
        }

        private void TxtDest_Drop(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetData(System.Windows.DataFormats.FileDrop) is string[] files && files.Length > 0) txtDest.Text = files[0];
        }

        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            _isPaused = !_isPaused;
            if (_isPaused)
            {
                btnPause.Content = "RESUME";
                _engine.Pause();
            }
            else
            {
                btnPause.Content = "PAUSE";
                _engine.Resume();
            }
        }

        private async void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text) || string.IsNullOrWhiteSpace(txtDest.Text))
            {
                System.Windows.MessageBox.Show("Please select both source and destination.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtThreads.Text, out int threads) || threads < 1)
                threads = Environment.ProcessorCount;

            _settings.ThreadCount = threads;
            _settings.VerifyChecksums = chkVerify.IsChecked == true;
            _settings.DefaultMode = (TransferMode)cmbMode.SelectedIndex;
            SettingsManager.SaveSettings(_settings);

            btnStart.IsEnabled = false;
            btnStop.IsEnabled = true;
            btnPause.IsEnabled = true;
            activeTransferBorder.Opacity = 1;
            
            txtLog.Clear();
            FileProgressList.Clear();
            _speedSamples.Clear();
            _isTransferring = true;
            _uiTimer.Start();

            var excludePatterns = txtExclude.Text
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .ToList();

            await _engine.StartTransferAsync(
                txtSource.Text,
                txtDest.Text,
                _settings.DefaultMode,
                threads,
                _settings.BufferSize,
                _settings.MaxRetries,
                _settings.VerifyChecksums,
                excludePatterns);

            btnStart.IsEnabled = true;
            btnStop.IsEnabled = false;
            btnPause.IsEnabled = false;
            _isPaused = false;
            btnPause.Content = "PAUSE";
            activeTransferBorder.Opacity = 0;
            _isTransferring = false;
            _uiTimer.Stop();
            
            progressBar.Value = 100;
            lblPercentage.Text = "100%";
            lblStatus.Text = "Completed";
            lblSpeed.Text = "0 MB/s";
            _notifyIcon.Text = "VelocityFS";

            _notifyIcon.ShowBalloonTip(3000, "Transfer Complete", $"Successfully processed {_latestProgress?.FilesCompleted ?? 0} files.", System.Windows.Forms.ToolTipIcon.Info);
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            _engine.StopTransfer();
            btnStop.IsEnabled = false;
            btnPause.IsEnabled = false;
            activeTransferBorder.Opacity = 0;
            _isTransferring = false;
        }

        private string FormatBytes(double bytes)
        {
            string[] suffix = { "B", "KB", "MB", "GB", "TB" };
            int i = 0;
            double dblSByte = bytes;
            while (dblSByte >= 1024 && i < suffix.Length - 1)
            {
                dblSByte /= 1024;
                i++;
            }
            return $"{dblSByte:0.##} {suffix[i]}";
        }
    }
}