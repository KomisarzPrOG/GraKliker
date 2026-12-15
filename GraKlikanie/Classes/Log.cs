namespace GraKlikanie
{
    public enum LogType { Attack, Dodge, Defend, Transaction, Death }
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
            LogType.Death => "logdeathicon",
            _ => "logattackicon"
        };

        public Log(LogType type, string message)
        {
            Type = type;
            Message = message;
        }
    }
}
