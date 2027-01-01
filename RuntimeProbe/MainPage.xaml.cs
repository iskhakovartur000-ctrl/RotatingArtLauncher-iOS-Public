using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Microsoft.Maui.Storage;

namespace RuntimeProbe;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private async void OnRunTestsClicked(object sender, EventArgs e)
    {
        var lines = new List<string>
        {
            $"Framework: {RuntimeInformation.FrameworkDescription}",
            $"DynamicCodeSupported: {RuntimeFeature.IsDynamicCodeSupported}",
            $"DynamicCodeCompiled: {RuntimeFeature.IsDynamicCodeCompiled}"
        };

        try
        {
            var dynamicMethod = new DynamicMethod("RuntimeProbe_Return42", typeof(int),
                Type.EmptyTypes, typeof(MainPage).Module);
            var il = dynamicMethod.GetILGenerator();
            il.Emit(OpCodes.Ldc_I4, 42);
            il.Emit(OpCodes.Ret);
            var function = (Func<int>)dynamicMethod.CreateDelegate(typeof(Func<int>));
            var value = function();
            lines.Add(value == 42 ? "PASS: Reflection.Emit returned 42" :
                $"FAIL: Reflection.Emit returned {value}");
        }
        catch (Exception ex)
        {
            lines.Add($"FAIL: Reflection.Emit: {ex.GetType().Name}: {ex.Message}");
        }

        try
        {
            var pluginPath = Path.Combine(FileSystem.AppDataDirectory, "ProbePlugin.dll");
            await using (var source = await FileSystem.OpenAppPackageFileAsync("ProbePlugin.dll"))
            await using (var destination = File.Create(pluginPath))
                await source.CopyToAsync(destination);

            var loadContext = new AssemblyLoadContext("RuntimeProbe.Plugin");
            var assembly = loadContext.LoadFromAssemblyPath(pluginPath);
            var type = assembly.GetType("ProbePlugin.ProbeEntry", throwOnError: true)!;
            var method = type.GetMethod("Run", BindingFlags.Public | BindingFlags.Static)
                ?? throw new MissingMethodException("ProbePlugin.ProbeEntry.Run");
            var result = method.Invoke(null, null)?.ToString() ?? "(null)";
            lines.Add($"PASS: external DLL loaded and invoked: {result}");
        }
        catch (Exception ex)
        {
            lines.Add($"FAIL: external DLL load/invoke: {ex.GetType().Name}: {ex.Message}");
            if (ex.InnerException is not null)
                lines.Add($"Inner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
        }

        ResultLabel.Text = string.Join("\n\n", lines);
    }
}
