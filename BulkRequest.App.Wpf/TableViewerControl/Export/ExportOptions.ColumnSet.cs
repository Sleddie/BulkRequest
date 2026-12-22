using System.Globalization;
using System.Windows.Data;

namespace BulkRequest.App.Wpf.TableView
{
    public partial class ExportOptions
    {
        public ColumnSet ColumnSetOption
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    OnPropertyChanged(nameof(ColumnSetOption));
                }
            }
        } = ColumnSet.All;
    }

    public enum ColumnSet
    {
        None,
        All,
        Visible
    }

    public class ColumnSetToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null || parameter is null)
                return false;

            return value.Equals(parameter);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not bool isChecked
                || !isChecked
                || parameter is null)
                return Binding.DoNothing;

            return parameter;
        }
    }
}
