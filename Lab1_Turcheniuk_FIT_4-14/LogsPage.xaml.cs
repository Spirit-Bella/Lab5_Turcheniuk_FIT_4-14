using System.IO;
using System.Linq;
using System.Text;

namespace Lab1_Turcheniuk_FIT_4_14;

public partial class LogsPage : ContentPage
{
    public LogsPage()
    {
        InitializeComponent();
        LoadLogs();
    }

    private void LoadLogs()
    {
        try
        {
            string logFolder = Path.Combine(
                FileSystem.AppDataDirectory,
                "logs");

            if (!Directory.Exists(logFolder))
            {
                LogsEditor.Text =
                    "Папка логів не знайдена.";

                return;
            }

            var files = Directory.GetFiles(
                logFolder,
                "*.log");

            if (files.Length == 0)
            {
                LogsEditor.Text =
                    "Логи відсутні.";

                return;
            }

            string latestFile =
                files.OrderByDescending(
                    File.GetLastWriteTime)
                .First();

            using var stream = new FileStream(
                latestFile,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite);

            using var reader = new StreamReader(stream);

            _allLogs = reader.ReadToEnd();

            LogsEditor.Text = _allLogs;

        }
        catch (Exception ex)
        {
            LogsEditor.Text =
                ex.Message;
        }
    }

    private string _allLogs = string.Empty;

    private void LevelPicker_SelectedIndexChanged(
    object sender,
    EventArgs e)
    {
        if (LevelPicker.SelectedIndex < 0)
            return;

        string level =
            LevelPicker.Items[
                LevelPicker.SelectedIndex];

        if (level == "Усі")
        {
            LogsEditor.Text = _allLogs;

            return;
        }

        var filteredLines =
            _allLogs.Split('\n')
                    .Where(line =>
                        line.Contains($"[{level}]"));

        LogsEditor.Text =
            string.Join(
                Environment.NewLine,
                filteredLines);
    }
}
