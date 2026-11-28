using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Data.Sqlite;
using Serilog.Debugging;
using Serilog.Events;
using Serilog.Formatting.Json;

namespace FileManager
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static string LogDbPath { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            ConfigureLogging();
            RegisterGlobalExceptionHandlers();

            Log.Information("Приложение запущено");

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.Information("Приложение закрыто. Код выхода: {ExitCode}", e.ApplicationExitCode);
            Log.CloseAndFlush(); // сбросить буфер в SQLite

            base.OnExit(e);
        }

        private static void ConfigureLogging()
        {
            Serilog.Debugging.SelfLog.Enable(msg => System.Diagnostics.Debug.WriteLine(msg));

            try
            {

                string dir = GetLogDirectory();

                Directory.CreateDirectory(dir);
                string dbPath = Path.Combine(dir, "logs.db");

                LogDbPath = dbPath;

                var config = new LoggerConfiguration()
#if DEBUG
                    .MinimumLevel.Debug()
#else
                    .MinimumLevel.Information()
#endif
                    .Enrich.FromLogContext()
                    .WriteTo.SQLite(dbPath) // Запись в базу данных
                    .WriteTo.Logger(lc => lc
                        .Filter.ByIncludingOnly(e => e.Level <= LogEventLevel.Information)
                        .WriteTo.Console()) // Запись в консоль: только Debug и Information
                    .WriteTo.File(
                        new JsonFormatter(renderMessage: true),        // Запись в файл
                        Path.Combine(dir, "app.log"),
                        restrictedToMinimumLevel: LogEventLevel.Warning, // Warning и выше
                        rollingInterval: RollingInterval.Day,            // Новый файл каждый день
                        fileSizeLimitBytes: 10 * 1024 * 1024,            // Не больше 10 МБ
                        rollOnFileSizeLimit: true,
                        retainedFileCountLimit: 7);

                Log.Logger = config.CreateLogger();
                LimitLogRows(dbPath, 200);
            }
            catch (Exception ex)
            {
                // Логирование не удалось настроить, но приложение должно работать дальше.
                System.Diagnostics.Debug.WriteLine($"Не удалось настроить логирование: {ex}");
            }
        }

        private static string GetLogDirectory()
        {
#if DEBUG
            // При разработке: ищем папку с .csproj и кладём логи рядом
            var current = new DirectoryInfo(AppContext.BaseDirectory);
            while (current != null)
            {
                if (current.GetFiles("*.csproj").Length > 0)
                    return Path.Combine(current.FullName, "Logs");
                current = current.Parent;
            }
#endif
            // Release (или .csproj не найден): рядом с exe
            return Path.Combine(AppContext.BaseDirectory, "Logs");
        }

        private static void LimitLogRows(string dbPath, int maxRows)
        {
            try
            {
                using (var conn = new SqliteConnection($"Data Source={dbPath}"))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = $@"
                    DROP TRIGGER IF EXISTS trim_logs;
                    CREATE TRIGGER trim_logs
                    AFTER INSERT ON Logs
                    BEGIN
                        DELETE FROM Logs
                        WHERE rowid NOT IN (
                            SELECT rowid FROM Logs ORDER BY rowid DESC LIMIT {maxRows}
                        );
                    END;";
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                SelfLog.WriteLine("Не удалось создать триггер очистки логов: {0}", ex);
            }
        }

        private void RegisterGlobalExceptionHandlers()
        {
            // 1. UI-поток
            DispatcherUnhandledException += (s, e) =>
            {
                Log.Fatal(e.Exception, "Необработанное исключение в UI-потоке");

                MessageBox.Show(
                    "Произошла непредвиденная ошибка. Подробности записаны в журнал событий.",
                    "FileManager", MessageBoxButton.OK, MessageBoxImage.Error);

                e.Handled = true; // не закрывать приложение
            };

            // 2. Остальные потоки
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Log.Fatal(e.ExceptionObject as Exception,
                    "Необработанное исключение в фоновом потоке. Завершение: {IsTerminating}",
                    e.IsTerminating);

                if (e.IsTerminating)
                    Log.CloseAndFlush(); // приложение всё равно упадёт, сохраняем логи
            };

            // 3. Забытые Task
            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                Log.Error(e.Exception, "Необработанное исключение в Task");
                e.SetObserved();
            };
        }
    }
}