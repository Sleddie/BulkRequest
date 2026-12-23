using CodaQue.Request;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public partial class TableViewer : UserControl
    {
        public TableViewer()
        {
            InitializeComponent();
            SourceTable = new();
            ExportSettings = new();
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string Header
        {
            get => _outputHeaderLabel.Content.ToString() ?? "";
            set => _outputHeaderLabel.Content = value;
        }

        [Browsable(false)]
        [Category("Config")]
        public ResultTableUnit? ResultUnit { get; set; }

        public void RefreshData()
        {
            //_outputListView.ItemsSource = null;
            //_outputListView.ItemsSource = SourceTable.DefaultView;
            _outputDataGrid.ItemsSource = null;
            _outputDataGrid.ItemsSource = SourceTable.DefaultView;
            ResetExportSettings();
        }

        public void CopySelected(bool withHeaders)
        {
            _outputDataGrid.ClipboardCopyMode = withHeaders
                ? DataGridClipboardCopyMode.IncludeHeader
                : DataGridClipboardCopyMode.ExcludeHeader;
            ApplicationCommands.Copy.Execute(null, _outputDataGrid);
            _outputDataGrid.ClipboardCopyMode = DataGridClipboardCopyMode.ExcludeHeader;
        }

        private void UpdateRowsCount()
        {
            _outputStatusTextBlock.Content = "Всего строк: " +
                $"{SourceTable.Rows.Count}";
        }

        private void OutputDataGrid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.C:
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                    {
                        CopySelected(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));
                        e.Handled = true;
                    }
                    break;
            }
        }

        private void OutputExportButton_Click(object sender, RoutedEventArgs e)
        {
            Export();
        }
    }
}
