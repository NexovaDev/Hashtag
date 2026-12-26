namespace Hashtag
{
	internal static class Program
	{
		[STAThread]
		private static void Main(string[] args)
		{
			MainWindow.Run(args.Length > 0 ? args[0] : null);
		}
	}
}
