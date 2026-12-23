using CodaQue.Request;

namespace BulkRequest.App.Wpf.TableView
{
    public class TableViewerUnit : ResultTableUnit
    {
        public TableViewer? OutputControl
        {
            get;
            init
            {
                field = value;

                if (field is not null)
                {
                    ResultTableRowAdded += field.AddTableRowAsync;
                    ResultChanged += field.AddTableAsync;
                    TotalCountChanged += OutputUnit_TotalCountChanged;
                }
            }
        }

        private void OutputUnit_TotalCountChanged(uint totalCount)
        {
            if (totalCount == 0)
            {
                OutputControl?.ClearTableAsync();
            }
        }
    }
}
