using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace KRDesktopHub.WidgetFramework.PreviewShell;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var window = new MainWindow();
        MainWindow = window;
        var smokeTest = e.Args.Any(argument =>
            string.Equals(argument, "--smoke-test", StringComparison.OrdinalIgnoreCase));
        var smokeResultPath = ReadOption(e.Args, "--smoke-result");

        if (!smokeTest)
        {
            window.Show();
            return;
        }

        if (string.IsNullOrWhiteSpace(smokeResultPath))
        {
            throw new InvalidOperationException("--smoke-result is required with --smoke-test.");
        }

        window.Loaded += (_, _) =>
        {
            Dispatcher.BeginInvoke(
                DispatcherPriority.ApplicationIdle,
                new Action(() =>
                {
                    try
                    {
                        window.RunAutomatedSmokeReplay();
                        File.WriteAllText(smokeResultPath, "PASS\n");
                        Shutdown(0);
                    }
                    catch (Exception exception)
                    {
                        File.WriteAllText(smokeResultPath, $"FAIL\n{exception}\n");
                        Shutdown(1);
                    }
                }));
        };
        window.Show();
    }

    private static string? ReadOption(IReadOnlyList<string> args, string option)
    {
        for (var index = 0; index < args.Count - 1; index++)
        {
            if (string.Equals(args[index], option, StringComparison.OrdinalIgnoreCase))
            {
                return args[index + 1];
            }
        }

        return null;
    }
}
