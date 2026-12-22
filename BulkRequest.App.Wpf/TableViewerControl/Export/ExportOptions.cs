using System.ComponentModel;

namespace BulkRequest.App.Wpf.TableView
{
    public partial class ExportOptions : INotifyPropertyChanged
    {
        public bool IsInitial { get; private set; } = true;

        public string FilePath
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    OnPropertyChanged(nameof(FilePath));
                }
            }
        } = "";

        public bool WithHeaders
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    OnPropertyChanged(nameof(WithHeaders));
                }
            }
        } = true;

        public void SetOptions(ExportOptions source)
        {
            IsInitial = source.IsInitial;
            FilePathDialog = source.FilePathDialog;
            FilePath = source.FilePath;
            WithHeaders = source.WithHeaders;
            ColumnSetOption = source.ColumnSetOption;
        }

        public bool CheckSettings()
        {
            return !IsInitial
                && !string.IsNullOrWhiteSpace(FilePath)
                && ColumnSetOption is not ColumnSet.None;
        }

        protected internal void SetFilePath()
        {
            SetDefaultFilePathDialog();

            if (FilePathDialog is null
                || FilePathDialog.ShowDialog() is false)
            {
                return;
            }

            IsInitial = false;
            FilePath = FilePathDialog.FileName;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
