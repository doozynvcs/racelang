using System.Globalization;
using System.Runtime.CompilerServices;

namespace Cartable.Tests;

/// <summary>
/// Every test project reads messages in English and formats numbers the invariant way, whatever the language of the
/// machine that runs it; a test that checks another language asks for it.
/// </summary>
static class TestCulture
{
    public static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");

    [ModuleInitializer]
    internal static void Initialize()
    {
        CultureInfo.DefaultThreadCurrentUICulture = English;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
    }
}
