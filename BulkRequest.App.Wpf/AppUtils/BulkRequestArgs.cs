using BulkRequest.Connect;
using System.Text.Json.Serialization;

namespace BulkRequest.App.Wpf
{
    public class BulkRequestArgs
    {
        /// <summary>Режим опроса</summary>
        public static readonly string[] ConnectionModeArgKey = ["-m", "-mode"];

        /// <summary>Имя группы серверов</summary>
        public static readonly string[] ServerGroupNameArgKey = ["-g", "-group"];
        /// <summary>Сервера (не реализовано)</summary>
        public static readonly string[] ServerIpPortArgKey = ["-s", "-server"];
        /// <summary>Базы данных (не реализовано)</summary>
        public static readonly string[] DatabaseNameArgKey = ["-d", "-db", "-database"];
        /// <summary>Схемы/банки данных (не реализовано)</summary>
        public static readonly string[] SchemaNameArgKey = ["-b", "-bank", "-schema"];

        /// <summary>Логин</summary>
        public static readonly string[] LoginArgKey = ["-l", "-login", "-username"];
        /// <summary>Пароль</summary>
        public static readonly string[] PasswordArgKey = ["-p", "-pw", "-password"];

        /// <summary>Файл запроса</summary>
        public static readonly string[] QueryTextFileArgKey = ["-f", "-file"];

        public static readonly IEnumerable<string> Keys =
            ConnectionModeArgKey
            .Union(ServerGroupNameArgKey)
            .Union(ServerIpPortArgKey)
            .Union(DatabaseNameArgKey)
            .Union(SchemaNameArgKey)
            .Union(LoginArgKey)
            .Union(PasswordArgKey)
            .Union(QueryTextFileArgKey);

        private static string? GetParamFromArgs(string[] paramKeys, string[] args)
        {
            int keyIndex = args.IndexOfAny(paramKeys);
            return (keyIndex == -1) ? null : args[keyIndex + 1];
        }

        public BulkRequestArgs(params string[] args)
        {
            Args = args;

            if (args is null || args.Length == 0)
            {
                return;
            }

            if (!Keys.Contains(args[0]))
            {
                QueryTextFile = args[0];
            }
            else
            {
                QueryTextFile = GetParamFromArgs(QueryTextFileArgKey, args);
            }

            ConnectionModeName = GetParamFromArgs(ConnectionModeArgKey, args);
            ServerGroupName = GetParamFromArgs(ServerGroupNameArgKey, args);
            ServerIpPort = GetParamFromArgs(ServerIpPortArgKey, args);
            DatabaseName = GetParamFromArgs(DatabaseNameArgKey, args);
            SchemaName = GetParamFromArgs(SchemaNameArgKey, args);
            Login = GetParamFromArgs(LoginArgKey, args);
            Password = GetParamFromArgs(PasswordArgKey, args);
        }

        [JsonIgnore]
        public string[]? Args { get; private set; }

        public string? ConnectionModeName { get; set; }
        public ConnectionMode ConnectionMode
        {
            get => Enum.TryParse(ConnectionModeName, out ConnectionMode mode)
                ? mode
                : ConnectionMode.None;
            private set => ConnectionModeName = value.ToString();
        }

        public string? ServerGroupName { get; set; }
        public string? ServerIpPort { get; set; }

        public string? DatabaseName { get; set; }
        public string? SchemaName { get; set; }

        // public ConnectionParams? ConnectionParams { get; private set; }
        
        public string? Login { get; set; }
        [JsonIgnore]
        public string? Password { get; set; }

        public string? QueryTextFile { get; set; }
    }
}
