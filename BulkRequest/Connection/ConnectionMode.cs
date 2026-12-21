using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BulkRequest.Connect
{
  public enum ConnectionMode {
    [Display(Name = "")]
    None = 0,
    [Display(Name = "Схема")]
    Schema = 1,
    [Display(Name = "База данных")]
    Database = 3,
    [Display(Name = "Сервер")]
    Server = 5,
    [Display(Name = "Группа серверов")]
    Bulk = 7
  }
  
  public record ConnectionModeItem(
    string Name,
    ConnectionMode Mode)
  {
      public static implicit operator ConnectionModeItem(ConnectionMode mode)
      {
          string? modeName = typeof(ConnectionMode)
              .GetField(mode.ToString())?
              .GetCustomAttribute<DisplayAttribute>()?
            .GetName();
          return new(modeName ?? mode.ToString(),
              mode);
      }
  
      public static implicit operator ConnectionMode(ConnectionModeItem modeItem) =>
          modeItem.Mode;
  }
  
  public static class ConnectionModeItemCollection
  {
    public static List<ConnectionModeItem> GetConnectionModes()
    {
      List<ConnectionModeItem> connectionModes = [];
      
      foreach (var mode in Enum.GetValues<ConnectionMode>())
      {
        connectionModes.Add(mode);
      }
      
      return connectionModes;
    }
  }
}
