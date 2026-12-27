
using System.Text;

using ConsoleProgressBar;

//-----------------------------------------------------------------------------------------------------------------------------------------
namespace ConsoleProgressBarTests;

//-----------------------------------------------------------------------------------------------------------------------------------------
public sealed class NonInteractiveConsoleTests
{

	[Fact]
	public void ConsoleReal_RedirectedMode_UsesSafeFallbacks()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut = ConsoleReal.CreateNonInteractive();

		//--- ASSERT ----------------------------------------------------------
		Assert.False(sut.IsInteractive);
		Assert.Equal(80,					sut.WindowWidth);
		Assert.Equal(0,						sut.CursorLeft);
		Assert.Equal(0,						sut.CursorTop);
		Assert.Equal(ConsoleColor.Gray,		sut.ForegroundColor);
		Assert.Equal(ConsoleColor.Black,	sut.BackgroundColor);

		Exception? exception = Record.Exception(() =>
		{
			sut.CursorLeft		= 42;
			sut.CursorTop		= 24;
			sut.CursorVisible	= false;
			sut.ForegroundColor	= ConsoleColor.Magenta;
			sut.BackgroundColor	= ConsoleColor.DarkCyan;
			sut.SetCursorPosition(10, 20);
		});

		Assert.Null(exception);
		Assert.Equal(0,						sut.CursorLeft);
		Assert.Equal(0,						sut.CursorTop);
	}

	[Fact]
	public void ConsoleReal_RedirectedMode_WriteMethodsStillForwardOutput()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut				= ConsoleReal.CreateNonInteractive();
		StringWriter consoleOutput	= new();
		TextWriter originalOutput	= Console.Out;

		try
		{
			Console.SetOut(consoleOutput);

			//--- ACT ---------------------------------------------------------
			sut.Write('X');
			sut.Write("Test");
			sut.WriteLine();
			sut.WriteLine("Line");

			//--- ASSERT ------------------------------------------------------
			Assert.Equal("XTest" + Environment.NewLine + "Line" + Environment.NewLine, consoleOutput.ToString());
		}
		finally
		{
			Console.SetOut(originalOutput);
		}
	}

	[Fact]
	public void OutputEncoding_GetSet_ForwardsToConsole()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut				= ConsoleReal.CreateNonInteractive();
		Encoding originalEncoding	= Console.OutputEncoding;
		Encoding expectedEncoding	= Encoding.UTF8;

		try
		{
			//--- ACT -------------------------------------------------------------
			sut.OutputEncoding		= expectedEncoding;
			Encoding actualEncoding = sut.OutputEncoding;

			//--- ASSERT ----------------------------------------------------------
			Assert.Equal(expectedEncoding,	actualEncoding);
			Assert.Equal(expectedEncoding,	Console.OutputEncoding);
		}
		finally
		{
			// Restore original encoding
			Console.OutputEncoding = originalEncoding;
		}
	}

	[Fact]
	public void ForegroundColor_GetSet_IgnoresSetter()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleColor testColor				= ConsoleColor.Magenta;
		ConsoleColor originalConsoleColor	= Console.ForegroundColor;

		ConsoleReal sut						= ConsoleReal.CreateNonInteractive();
		Assert.NotEqual(testColor, originalConsoleColor);   //--- test would be pointless, if the colors are equal to begin with ---

		//--- ACT ------------------------------------------------------------
		sut.ForegroundColor = testColor;

		//--- ASSERT ---------------------------------------------------------
		Assert.Equal(originalConsoleColor, sut.ForegroundColor);

		//--- will not change the actual console color ---
		// windows returns gray, Linux returns -1
		Assert.Equal(originalConsoleColor,	Console.ForegroundColor);
	}

	[Fact]
	public void BackgroundColor_GetSet_IgnoresSetter()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleColor testColor				= ConsoleColor.DarkCyan;
		ConsoleColor originalConsoleColor	= Console.BackgroundColor;

		ConsoleReal sut						= ConsoleReal.CreateNonInteractive();
		Assert.NotEqual(testColor, originalConsoleColor);   //--- test would be pointless, if the colors are equal to begin with ---

		//--- ACT ---------------------------------------------------------
		sut.BackgroundColor = testColor;

		//--- ASSERT ------------------------------------------------------
		Assert.Equal(originalConsoleColor,	sut.BackgroundColor);

		//--- will not change the actual console color ---
		Assert.Equal(originalConsoleColor,	Console.BackgroundColor);
	}

	[Fact]
	public void WindowWidth_Get_ReturnsDebugConsoleWidth()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut		= ConsoleReal.CreateNonInteractive();
		int expectedWidth	= ConsoleReal.DEFAULT_NON_INTERACTIVE_WIDTH;

		//--- ACT -------------------------------------------------------------
		int actualWidth		= sut.WindowWidth;

		//--- ASSERT ----------------------------------------------------------
		Assert.Equal(expectedWidth, actualWidth);
	}

	[Fact]
	public void CursorLeft_GetSet_IgnoresSetter()
	{
		//--- ARRANGE ---------------------------------------------------------
		const int TEST_POSITION		= 42;
		const int EXPECTED_POSITION	= 0;

		ConsoleReal sut				= ConsoleReal.CreateNonInteractive();
		Assert.NotEqual(TEST_POSITION, sut.CursorLeft);		//--- test would be pointless, if the positions are equal to begin with ---

		//--- ACT -------------------------------------------------------------
		sut.CursorLeft = TEST_POSITION;

		//--- ASSERT ----------------------------------------------------------
		int actualPosition = sut.CursorLeft;
		Assert.Equal(EXPECTED_POSITION, actualPosition);
	}

	[Fact]
	public void CursorTop_GetSet_RetainsValue()
	{
		//--- ARRANGE ---------------------------------------------------------
		const int TEST_POSITION		= 24;
		const int EXPECTED_POSITION	= 0;

		ConsoleReal sut			= ConsoleReal.CreateNonInteractive();
		Assert.NotEqual(TEST_POSITION, EXPECTED_POSITION);		//--- test would be pointless, if the positions are equal to begin with ---

		//--- ACT -------------------------------------------------------------
		sut.CursorTop = TEST_POSITION;

		//--- ASSERT ----------------------------------------------------------
		int actualPosition = sut.CursorTop;
		Assert.Equal(EXPECTED_POSITION, actualPosition);
	}

	[Fact]
	public void CursorVisible_Set_DoesNotThrowException()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut = ConsoleReal.CreateNonInteractive();
		Exception? exception;

		//--- ACT & ASSERT ----------------------------------------------------
		// The setter doesn't do anything but should not throw an exception
		exception = Record.Exception(() => sut.CursorVisible = false);
		Assert.Null(exception);

		exception = Record.Exception(() => sut.CursorVisible = true);
		Assert.Null(exception);
	}

	[Fact]
	public void SetCursorPosition_DoesNotThrowException()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut = ConsoleReal.CreateNonInteractive();

		//--- ACT -------------------------------------------------------------
		// Method doesn't do anything but should not throw an exception
		Exception? exception = Record.Exception(
			() => sut.SetCursorPosition(10, 20));

		//--- ASSERT ----------------------------------------------------------
		Assert.Null(exception);
	}

	[Fact]
	public void Write_String_ForwardsToConsole()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut				= ConsoleReal.CreateNonInteractive();
		const string TEST_TEXT		= "Test string";
		StringWriter consoleOutput	= new();
		TextWriter originalOutput	= Console.Out;

		try
		{
			Console.SetOut(consoleOutput);

			//--- ACT -------------------------------------------------------------
			sut.Write(TEST_TEXT);

			//--- ASSERT ----------------------------------------------------------
			string actualOutput = consoleOutput.ToString();
			Assert.Equal(TEST_TEXT, actualOutput);
		}
		finally
		{
			// Restore original output
			Console.SetOut(originalOutput);
		}
	}

	[Fact]
	public void Write_Char_ForwardsToConsole()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut				= ConsoleReal.CreateNonInteractive();
		const char TEST_CHAR		= 'X';
		const string EXPECTED_TEXT	= "X";
		StringWriter consoleOutput	= new();
		TextWriter originalOutput	= Console.Out;

		try
		{
			Console.SetOut(consoleOutput);

			//--- ACT -------------------------------------------------------------
			sut.Write(TEST_CHAR);

			//--- ASSERT ----------------------------------------------------------
			string actualOutput = consoleOutput.ToString();
			Assert.Equal(EXPECTED_TEXT, actualOutput);
		}
		finally
		{
			// Restore original output
			Console.SetOut(originalOutput);
		}
	}

	[Fact]
	public void WriteLine_Empty_ForwardsToConsole()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleReal sut				= ConsoleReal.CreateNonInteractive();
		string expectedText			= Environment.NewLine;
		StringWriter consoleOutput	= new();
		TextWriter originalOutput	= Console.Out;

		try
		{
			Console.SetOut(consoleOutput);

			//--- ACT -------------------------------------------------------------
			sut.WriteLine();

			//--- ASSERT ----------------------------------------------------------
			string actualOutput = consoleOutput.ToString();
			Assert.Equal(expectedText, actualOutput);
		}
		finally
		{
			// Restore original output
			Console.SetOut(originalOutput);
		}
	}
}