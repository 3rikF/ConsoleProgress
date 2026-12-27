
using System.Diagnostics.CodeAnalysis;
using System.Text;

//-----------------------------------------------------------------------------------------------------------------------------------------
namespace ConsoleProgressBar;

//--- implement everything using the console itself ---
[ExcludeFromCodeCoverage(Justification = "While testing, this can only cover the non-interactive-logic")]
public sealed class ConsoleReal : IConsole
{
	//-----------------------------------------------------------------------------------------------------------------
	#region Fields

	public const int DEFAULT_NON_INTERACTIVE_WIDTH = 80;
	private readonly Func<bool> _isInteractive;

	#endregion Fields

	//-----------------------------------------------------------------------------------------------------------------
	#region Construction

	private ConsoleReal(Func<bool> isInteractiveDelegate)
	{
		_isInteractive = isInteractiveDelegate
			?? throw new ArgumentNullException(nameof(isInteractiveDelegate));
	}

	public ConsoleReal()
		: this(() => !Console.IsOutputRedirected)
	{ }

	//--- for testing purposes only ---
	internal static ConsoleReal CreateNonInteractive()
		=> new (() => false);

	#endregion Construction

	//-----------------------------------------------------------------------------------------------------------------
	#region Properties

	public bool IsInteractive
		=> _isInteractive();

	public Encoding OutputEncoding
	{
		get => Console.OutputEncoding;
		set => Console.OutputEncoding = value;
	}

	public ConsoleColor ForegroundColor
	{
		get => IsInteractive ? Console.ForegroundColor : ConsoleColor.Gray;
		set
		{
			if (IsInteractive)
				Console.ForegroundColor = value;
		}
	}

	public ConsoleColor BackgroundColor
	{
		get => IsInteractive ? Console.BackgroundColor : ConsoleColor.Black;
		set
		{
			if (IsInteractive)
				Console.BackgroundColor = value;
		}
	}

	public int WindowWidth
		=> IsInteractive ? Console.WindowWidth : DEFAULT_NON_INTERACTIVE_WIDTH;

	public int CursorLeft
	{
		get => IsInteractive ? Console.CursorLeft : 0;
		set
		{
			if (IsInteractive)
				Console.CursorLeft = value;
		}
	}

	public int CursorTop
	{
		get => IsInteractive ? Console.CursorTop : 0;
		set
		{
			if (IsInteractive)
				Console.CursorTop = value;
		}
	}

	public bool CursorVisible
	{
		set
		{
			if (IsInteractive)
				Console.CursorVisible = value;
		}
	}

	public void SetCursorPosition(int left, int top)
	{
		if (IsInteractive)
			Console.SetCursorPosition(left, top);
	}

	public void Write(char value)
		=> Console.Write(value);

	public void Write(string value)
		=> Console.Write(value);

	public void WriteLine()
		=> Console.WriteLine();

	public void WriteLine(string value)
		=> Console.WriteLine(value);

	#endregion Properties
}
