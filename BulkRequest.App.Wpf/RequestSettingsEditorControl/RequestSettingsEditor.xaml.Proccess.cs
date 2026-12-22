using BulkRequest.Command;
using BulkRequest.Connect;
using EcoSQL.Dbms;
using EcoSQL.Dbms.PostgreSql;
using EcoSQL.Request;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Windows;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf
{
    public partial class RequestSettingsEditor
    {
        [Browsable(false)]
        [Category("Config")]
        public QueryTextEditor? QueryTextControl
        {
            get;
            set
            {
                field = value;
                field?.TextSelectionChanged += RequestSettingsEditor_TextSelectionChanged;
            }
        }

        protected string SelectedQueryText
        {
            get
            {
                return QueryTextControl is null
                    ? ""
                    : QueryTextControl.GetSelectedText();
            }
        }

        protected string QueryTextToExecute
        {
            get
            {
                if (QueryTextControl is null)
                {
                    return "";
                }

                string selectedQueryText = SelectedQueryText;
                return string.IsNullOrEmpty(selectedQueryText)
                    ? QueryTextControl.GetQueryText()
                    : selectedQueryText;
            }
        }

        [Browsable(false)]
        [Category("Config")]
        public ResultUnit<DataBankQueryInfo>? QueryUnit { get; set; }

        [Browsable(false)]
        [Category("Config")]
        public ResultTableUnit? ResultUnit
        {
            get;
            set
            {
                field = value;

                if (field is not null)
                {
                    field.CountChanged += RequestSettingsEditor_CountChanged;
                    field.TotalCountChanged += RequestSettingsEditor_CountChanged;
                    field.ResultChanged += RequestSettingsEditor_ResultChanged;
                }
            }
        }

        [Browsable(true)]
        [Category("Config")]
        public int RequestTimeout { get; set; } = 120;

        protected bool IsExecuting { get; set; }
        private CancellationTokenSource? CancellationTokenSource { get; set; }
        protected bool IsCancelable => CancellationTokenSource is not null;
        protected bool IsCancelled =>
            CancellationTokenSource is not null
            && CancellationTokenSource.IsCancellationRequested;

        private bool CheckIfExecuting() =>
            CancellationTokenSource is not null
            && !CancellationTokenSource.IsCancellationRequested
            && (ResultUnit?.TotalCount) > 0
            && (ResultUnit?.Count) < (ResultUnit?.TotalCount);

        private void UpdateLaunchButtonText()
        {
            if (!IsHandlersEnabled)
                return;

            if (IsExecuting)
            {
                LaunchButtonText = IsCancelled
                    ? "Прерывание..."
                    : "Выполнение...";

                if (ResultUnit is not null && ResultUnit.TotalCount > 0)
                {
                    LaunchButtonText += $" {ResultUnit.Count}/{ResultUnit.TotalCount}";
                }

                return;
            }

            if (string.IsNullOrEmpty(SelectedQueryText))
            {
                LaunchButtonText = ExecuteAllText;
            }
            else
            {
                LaunchButtonText = ExecuteSelectionText;
            }
        }

        private void UpdateLaunchButton()
        {
            if (!IsHandlersEnabled)
                return;

            if (IsCancelled && (ResultUnit is null || ResultUnit.TotalCount <= 0))
            {
                IsExecuting = false;
            }

            UpdateLaunchButtonText();
            _requestLaunchButton.IsEnabled = !IsExecuting;
            _requestCancelButton.IsEnabled = IsExecuting && IsCancelable;

            if (IsExecuting)
            {
                _requestCancelButton.Visibility = Visibility.Visible;
                Grid.SetColumnSpan(_requestLaunchButton, 1);
            }
            else
            {
                _requestCancelButton.Visibility = Visibility.Collapsed;
                Grid.SetColumnSpan(_requestLaunchButton, 2);
            }
        }

        private bool CheckBeforeLaunch(IMessageUnit? messageUnit)
        {
            bool isOk = true;

            if (IsExecuting)
            {
                messageUnit?.Message =
                    "В процессе выполнения запроса!";
                isOk = false;
            }

            if (Parameters is null)
            {
                messageUnit?.Message =
                    $"Не заданы параметры подключения!{Environment.NewLine}";
                isOk = false;
            }

            if (QueryTextControl is null)
            {
                messageUnit?.Message =
                    $"Не задан элемент редактирования текста запроса ({nameof(QueryTextControl)})!{Environment.NewLine}";
                isOk = false;
            }
            else if (string.IsNullOrWhiteSpace(QueryTextToExecute))
            {
                messageUnit?.Message =
                    $"Пустой текст запроса!{Environment.NewLine}";
                isOk = false;
            }

            return isOk;
        }

        private void RequestSettingsEditor_CountChanged(uint obj)
        {
            if (ResultUnit is not null && ResultUnit.Count > 0 && ResultUnit.TotalCount > 0)
            {
                ResultUnit.Message = $"{ResultUnit.Count}/{ResultUnit.TotalCount}{Environment.NewLine}";
            }

            IsExecuting = CheckIfExecuting();

            if (CancellationTokenSource is not null)
            {
                if (CancellationTokenSource.IsCancellationRequested)
                {
                    CancellationTokenSource = null;
                }
            }

            UpdateLaunchButton();
        }

        private void RequestSettingsEditor_ResultChanged(DataTable? obj)
        {
            if (ResultUnit is not null && ResultUnit.Result is not null)
            {
                ResultUnit.Message = $"Получено записей: {ResultUnit.Result.Rows.Count}";
            }
        }

        [Description("Происходит после нажатия кнопки \"Запросы UNION ALL\".")]
        public event RoutedEventHandler? GenerateQueriesButtonClick;

        [Description("Происходит после нажатия кнопки \"Выполнить\".")]
        public event RoutedEventHandler? LaunchButtonClick;

        [Description("Происходит после нажатия кнопки \"Прервать\".")]
        public event RoutedEventHandler? CancelButtonClick;

        private void DefaultGenerateQueries()
        {
            if (!IsHandlersEnabled
                || !CheckBeforeLaunch(QueryUnit))
                return;

            try
            {
                QueryUnit?.TotalCount = 0;
                QueryUnit?.Count = 0;

                if (QueryUnit is null)
                    return;

                IEnumerable<DataBankQueryInfo> queries = QueryBuilder.GetUnionAllQueriesInfo(
                    QueryTextToExecute,
                    Parameters!,
                    QueryUnit);

                foreach (DataBankQueryInfo query in queries)
                {
                    QueryUnit.Result = query;
                }
            }
            catch (Exception ex)
            {
                QueryUnit?.Message = ex.Message;
            }
        }

        private async void DefaultLaunch()
        {
            if (!IsHandlersEnabled
                || IsExecuting
                || !CheckBeforeLaunch(ResultUnit))
                return;

            try
            {
                ResultUnit?.TotalCount = 0;
                ResultUnit?.Count = 0;
                IsExecuting = true;
                CancellationTokenSource = new();
                UpdateLaunchButton();

                if (ResultUnit is null)
                    return;

                DbmsProviderAdapter providerAdapter = new PostgreSqlProviderAdapter();
                DbProviderFactory providerFactory =
                    providerAdapter.GetDbProviderFactory();
                ConnectionConfiguration.SetUsernamePassword(
                    Login,
                    Password);
                IsExecuting = await providerFactory.BulkSelectDataTableAsync(
                    QueryTextToExecute,
                    Parameters!,
                    ResultUnit,
                    CancellationTokenSource.Token,
                    commandTimeout: RequestTimeout)
                    && CheckIfExecuting();
                UpdateLaunchButton();
            }
            catch (OperationCanceledException)
            {
                ResultUnit?.Message = "Выполнение запроса прервано пользователем.";
            }
            catch (Exception ex)
            {
                ResultUnit?.Message = ex.Message;
            }
        }

        private void DefaultCancel()
        {
            if (!IsHandlersEnabled
                || !IsExecuting)
                return;

            CancellationTokenSource?.Cancel();
            UpdateLaunchButton();
        }

        private void OnGenerateQueriesButtonClick(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            GenerateQueriesButtonClick?.Invoke(sender, e);
        }

        private void OnLaunchButtonClick(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            LaunchButtonClick?.Invoke(sender, e);
        }

        private void OnCancelButtonClick(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            CancelButtonClick?.Invoke(sender, e);
        }
    }
}
