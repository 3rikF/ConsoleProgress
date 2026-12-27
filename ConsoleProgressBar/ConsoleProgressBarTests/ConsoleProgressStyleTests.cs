
using ConsoleProgressBar;

//-----------------------------------------------------------------------------------------------------------------------------------------
namespace ConsoleProgressBarTests;

//-----------------------------------------------------------------------------------------------------------------------------------------
public class ConsoleProgressStyleTests
{
	[Fact]
	public void Ctor_AssignsPropertiesCorrectly()
	{
		//--- ARRANGE ---------------------------------------------------------
		const bool TEST_SHOWFRACTIONS			= true;
		const bool TEST_SHOWFRAME				= false;
		const string TEST_FRAMELEFT				= "<";
		const string TEST_FRAMERIGHT			= ">";
		const char TEST_CHAREMPTY				= '-';
		const char TEST_CHARDONE				= '+';
		const string TEST_NAME					= "TestStyle";
		char[] TEST_PROGRESSCHARFRACTIONS		= ['a', 'b', 'c'];

		//--- ACT -------------------------------------------------------------
		ConsoleProgressStyle sut = new(
			TEST_SHOWFRACTIONS,
			TEST_SHOWFRAME,
			TEST_FRAMELEFT,
			TEST_FRAMERIGHT,
			TEST_CHAREMPTY,
			TEST_CHARDONE,
			TEST_PROGRESSCHARFRACTIONS,
			TEST_NAME
		);

		//--- ASSERT ----------------------------------------------------------
		Assert.Equal(TEST_SHOWFRACTIONS,			sut.ShowFractions);
		Assert.Equal(TEST_SHOWFRAME,				sut.ShowFrame);
		Assert.Equal(TEST_FRAMELEFT,				sut.FrameLeft);
		Assert.Equal(TEST_FRAMERIGHT,				sut.FrameRight);
		Assert.Equal(TEST_CHAREMPTY,				sut.CharEmpty);
		Assert.Equal(TEST_CHARDONE,					sut.CharDone);
		Assert.Equal(TEST_PROGRESSCHARFRACTIONS, 	sut.ProgressCharFractions);
		Assert.Equal(TEST_NAME,						sut.Name);
	}

	[Fact]
	public void Default_ReturnsModernEx()
	{
		//--- ARRANGE ---------------------------------------------------------
		ConsoleProgressStyle expected	= ConsoleProgressStyle.ModernEx;

		//--- ACT -------------------------------------------------------------
		ConsoleProgressStyle actual		= ConsoleProgressStyle.Default;

		//--- ASSERT ----------------------------------------------------------
		Assert.Equal(expected, actual);
	}
}
