using BulkRequest.Command;
using EcoSQL.Connect.Config;
using EcoSQL.Request;

namespace BulkRequest.App.Wpf.TextCollectionView
{
    public class QueryCollectionUnit : ResultUnit<DataBankQueryInfo>
    {
        public TextCollectionViewer? OutputControl
        {
            get;
            init
            {
                field = value;

                if (field is not null)
                {
                    ResultChanged += QueryCollectionUnit_ResultChanged;
                    TotalCountChanged += QueryCollectionUnit_TotalCountChanged;
                }
            }
        }

        private void QueryCollectionUnit_ResultChanged(DataBankQueryInfo? newQuery)
        {
            if (newQuery is not null)
            {
                DatabaseInfo? db = newQuery.Bank?.Database;
                OutputControl?.AddNewTextAsync(
                    newQuery.Text,
                    db is null ? null : $"БД: {db.Name}");
            }
        }

        private void QueryCollectionUnit_TotalCountChanged(uint totalCount)
        {
            if (totalCount == 0)
            {
                OutputControl?.ClearTextsAsync();
            }
        }
    }

    public class TextCollectionUnit : ResultUnit<string>
    {
        public TextCollectionViewer? OutputControl
        {
            get;
            init
            {
                field = value;

                if (field is not null)
                {
                    ResultChanged += TextCollectionUnit_ResultChanged;
                    TotalCountChanged += TextCollectionUnit_TotalCountChanged;
                }
            }
        }

        private void TextCollectionUnit_ResultChanged(string? newText)
        {
            OutputControl?.AddNewTextAsync(newText);
        }

        private void TextCollectionUnit_TotalCountChanged(uint totalCount)
        {
            if (totalCount == 0)
            {
                OutputControl?.ClearTextsAsync();
            }
        }
    }
}
