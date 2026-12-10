namespace GraKlikanie
{
    public enum LogType { Attack, Dodge, Defend, Transaction }
    public class Log
    {

        public LogType Type { get; set; }
        public string Message { get; set; }
        public string Icon => Type switch
        {
            LogType.Attack => "logattackicon",
            LogType.Transaction => "logtransactionicon",
            LogType.Dodge => "logdodgeicon",
            LogType.Defend => "logdefendicon",
            _ => "logattackicon"
        };

        public Log(LogType type, string message)
        {
            Type = type;
            Message = message;
        }
    }
}
