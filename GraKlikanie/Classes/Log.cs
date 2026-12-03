namespace GraKlikanie
{
    public partial class MainPage
    {
        public class Log
        {
            enum LogType { Attack, Transaction }

            private LogType _type { get; set; }
            public string Message { get; set; }
        }
    }
}
