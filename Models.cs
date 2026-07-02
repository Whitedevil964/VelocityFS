using System;

namespace RoboCopyApp
{
    public enum TransferMode
    {
        Copy,
        Move,
        Delete
    }

    public enum TransferState
    {
        Pending,
        Transferring,
        Verifying,
        Completed,
        Failed
    }

    public class FileTransferTask
    {
        public string SourcePath { get; set; } = string.Empty;
        public string DestinationPath { get; set; } = string.Empty;
        public long Size { get; set; }
        public TransferState State { get; set; } = TransferState.Pending;
        public string? ErrorMessage { get; set; }
        public int RetryCount { get; set; } = 0;
    }

    public class TransferProgressEventArgs : EventArgs
    {
        public long TotalBytesTransferred { get; set; }
        public long TotalBytes { get; set; }
        public int FilesCompleted { get; set; }
        public int TotalFiles { get; set; }
        public double SpeedBytesPerSecond { get; set; }
        public TimeSpan EstimatedTimeRemaining { get; set; }
        public string CurrentFile { get; set; } = string.Empty;
        public bool IsScanning { get; set; }
    }
}
