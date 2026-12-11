using Serilog;

namespace Lab1_Turcheniuk_FIT_4_14.Services
{
    public class CrashService
    {
        public void ReportCrash(Exception ex)
        {
            Log.Fatal(
                ex,
                "Аварійне завершення застосунку");
        }
    }
}
