using BulkRequest.App.Wpf.TableView;
using System.ComponentModel;
using System.Data;
using System.Windows.Controls;
using System.Windows.Data;

namespace BulkRequest.App.Wpf
{
    public partial class TableViewer
    {
        [Browsable(true)]
        [Category("Data")]
        public DataTable SourceTable
        {
            get;
            set
            {
                field = value;
                OnItemCollectionChanged(this, new());
            }
        }

        public void ClearTable()
        {
            //_outputListViewGrid.Columns.Clear();
            SourceTable = new();
        }

        public void ClearTableAsync() =>
            _outputGroupBox.Dispatcher.InvokeAsync(ClearTable);

        public void AddTableRow(DataRow anotherDataRow)
        {
            UpdateDataTableColumns(anotherDataRow.Table.Columns);
            AddDataTableRow(anotherDataRow);
            OnItemCollectionChanged(this, new EventArgs());
        }

        public void AddTableRowAsync(DataRow anotherTableRow) =>
            _outputGroupBox.Dispatcher.InvokeAsync(() =>
                AddTableRow(anotherTableRow));

        public void AddTable(DataTable? anotherTable)
        {
            if (anotherTable == null
                || anotherTable.Columns.Count == 0)
            {
                return;
            }

            //UpdateGridView(anotherTable);
            AddDataTable(anotherTable);
            OnItemCollectionChanged(this, new EventArgs());
        }

        public void AddTableAsync(DataTable? anotherTable)
        {
            if (anotherTable == null
                || anotherTable.Columns.Count == 0)
            {
                return;
            }

            _outputGroupBox.Dispatcher.InvokeAsync(() =>
                AddTable(anotherTable));
        }

        public void SetTable(DataTable? newTable)
        {
            ClearTable();
            AddTable(newTable);
        }

        public void SetTableAsync(DataTable? newTable)
        {
            ClearTableAsync();
            AddTableAsync(newTable);
        }

        [Obsolete("ListView не используется, данные выводятся в DataGrid.")]
        private void UpdateGridView(DataTable anotherTable)
        {
            foreach (DataColumn anotherTableColumn in anotherTable.Columns)
            {
                string memberBindingName = anotherTableColumn.GetCorrectMemberName();

                if (!_outputListViewGrid.Columns
                    .Any(c => c.Header.ToString() == anotherTableColumn.Caption))
                {
                    GridViewColumn newColumn = new()
                    {
                        Header = anotherTableColumn.Caption,
                        Width = double.NaN,
                        DisplayMemberBinding = new Binding(memberBindingName)
                    };
                    _outputListViewGrid.Columns.Add(newColumn);
                }
            }
        }

        private void UpdateDataTableColumns(DataColumnCollection anotherTableColumns)
        {
            foreach (DataColumn anotherTableColumn in anotherTableColumns)
            {
                string originalCaption = anotherTableColumn.Caption;
                string clearColumnName = anotherTableColumn.GetCorrectMemberName();
                anotherTableColumn.ColumnName = clearColumnName;

                if (anotherTableColumn.Caption != originalCaption)
                {
                    anotherTableColumn.Caption = originalCaption;
                }

                if (!SourceTable.Columns.Contains(clearColumnName))
                {
                    DataColumn newColumn = new(clearColumnName, anotherTableColumn.DataType)
                    {
                        Caption = originalCaption,
                        AllowDBNull = true
                    };
                    SourceTable.Columns.Add(newColumn);
                }
            }
        }

        private void AddDataTableRow(DataRow anotherDataRow)
        {
            DataRow newRow = SourceTable.NewRow();

            foreach (DataColumn anotherTableColumn in anotherDataRow.Table.Columns)
            {
                string dataMemberName = anotherTableColumn.ColumnName;

                if (SourceTable.Columns.Contains(dataMemberName))
                {
                    newRow[dataMemberName] = anotherDataRow[dataMemberName];
                }
            }

            SourceTable.Rows.Add(newRow);
            OnItemAdded(this, new EventArgs());
        }

        private void AddDataTable(DataTable anotherTable)
        {
            UpdateDataTableColumns(anotherTable.Columns);

            foreach (DataRow anotherTableRow in anotherTable.Rows)
            {
                AddDataTableRow(anotherTableRow);
            }
        }

        [Description("Происходит после любом изменении состава исходных данных: " +
            "изменения исходной таблицы данных, добавлении новой строки или таблицы.")]
        public event EventHandler? ItemCollectionChanged;

        [Description("Происходит, когда в исходные данные добавляется новый элемент " +
            "вне зависимости от причины такого добавления.")]
        public event EventHandler? ItemAdded;

        private void OnItemCollectionChanged(object sender, EventArgs e)
        {
            RefreshData();
            UpdateRowsCount();
            ItemCollectionChanged?.Invoke(sender, e);
        }

        private void OnItemAdded(object sender, EventArgs e)
        {
            UpdateRowsCount();
            ItemAdded?.Invoke(sender, e);
        }
    }
}
