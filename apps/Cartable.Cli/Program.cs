using System.Text;
using Cartable.Cli;
using Cartable.Cli.Output;

// Cartable writes UTF-8, accents included, whatever the code page of the console; without a byte order mark, so that a
// redirected output starts with its text. A process without a console on Windows cannot change it: it keeps its own.
try
{
    Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
}
catch (IOException) { }

return CartableApp.Run(args, Terminal.ForConsole(), Environment.GetEnvironmentVariable("CARTABLE_LANG"));
