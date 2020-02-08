using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Launcher
{
	internal static class Program
	{
		public static string GetFullExceptionString(this Exception e)
		{
			string text = string.Format("{0} error in {1}:\r\n\r\n{2}\r\n\r\n{3}", new object[]
			{
				e.GetType().FullName,
				e.Source,
				e.Message,
				e.StackTrace
			});
			for (Exception innerException = e.InnerException; innerException != null; innerException = innerException.InnerException)
			{
				text += string.Format("\r\n<... thrown by ...>\r\n{0} error in {1}:\r\n\r\n{2}\r\n\r\n{3}", new object[]
				{
					innerException.GetType().FullName,
					innerException.Source,
					innerException.Message,
					innerException.StackTrace
				});
			}
			return text;
		}

		private static int Launch(string Bin, IEnumerable<string> Params)
		{
			int exitCode;
			using (Process process = Process.Start(new ProcessStartInfo(Bin, string.Join(" ", Params))
			{
				UseShellExecute = false,
				RedirectStandardOutput = false
			}))
			{
				process.WaitForExit();
				exitCode = process.ExitCode;
			}
			return exitCode;
		}

		private static int Main(string[] args)
		{
			try
			{
				Environment.CurrentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
				List<System.ValueTuple<string, string>> list = (from o in Program.smethod_0()
																where File.Exists(o.Item2)
																select o).ToList<System.ValueTuple<string, string>>();
				if (list.Count == 0)
				{
					return 1;
				}
				HashSet<string> hashSet = new HashSet<string>(from a in args
															  select a.ToLowerInvariant());
				foreach (System.ValueTuple<string, string> valueTuple in list)
				{
					string Param = valueTuple.Item1;
					string item = valueTuple.Item2;
					if (hashSet.Contains(Param))
					{
						return Program.Launch(item, from p in hashSet
													where p != Param
													select p);
					}
				}
			}
			catch (Exception e)
			{
				File.WriteAllText("Launcher.log", e.GetFullExceptionString());
			}
			return Program.Launch(Program.smethod_0().First<System.ValueTuple<string, string>>().Item2, args);
		}

		[CompilerGenerated]
		//[return: TupleElementNames(new string[] { "Param", "Bin" })]
		internal static IEnumerable<System.ValueTuple<string, string>> smethod_0()
		{
			yield return new System.ValueTuple<string, string>("-dx9", "Win32\\RocketLeague.exe");
			yield return new System.ValueTuple<string, string>("-dx11", "Win64\\RocketLeague.exe");
			yield break;
		}
	}
}