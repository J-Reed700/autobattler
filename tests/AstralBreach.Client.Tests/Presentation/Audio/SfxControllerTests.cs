using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;

namespace AstralBreach.Client.Tests.Presentation.Audio;

public sealed class SfxControllerTests
{
    private readonly List<SfxCueId> _played = [];
    private readonly List<Exception> _reported = [];
    private readonly InvalidOperationException _bakeFailure = new("The bake failed.");
    private string _displayServer = "macOS";
    private int _displayReads;
    private int _starts;
    private Exception? _startFailure;

    [Theory]
    [InlineData("headless")]
    [InlineData("Headless")]
    [InlineData("HEADLESS")]
    public void AHeadlessDisplayNeverStartsPlaybackSoNothingIsBaked(string displayServer)
    {
        _displayServer = displayServer;
        SfxController controller = NewController();

        controller.EnsureStarted();
        controller.Play(SfxCueId.Attack);

        Assert.Equal(0, _starts);
        Assert.Empty(_played);
        Assert.Empty(_reported);
    }

    [Fact]
    public void ADisplayThatCanPlayStartsPlaybackOnce()
    {
        SfxController controller = NewController();

        controller.EnsureStarted();
        controller.EnsureStarted();
        controller.Play(SfxCueId.Attack);

        Assert.Equal(1, _starts);
        Assert.Equal([SfxCueId.Attack], _played);
    }

    [Fact]
    public void TheDisplayIsAskedOnceWhateverTheStartEndsIn()
    {
        SfxController controller = NewController();

        controller.EnsureStarted();
        controller.Play(SfxCueId.Attack);
        controller.Play(SfxCueId.Damage);

        Assert.Equal(1, _displayReads);
    }

    [Fact]
    public void APlayBeforeTheStartStartsPlayback()
    {
        SfxController controller = NewController();

        controller.Play(SfxCueId.Deploy);

        Assert.Equal(1, _starts);
        Assert.Equal([SfxCueId.Deploy], _played);
    }

    [Fact]
    public void AMutedPlayIsDropped()
    {
        SfxController controller = NewController();
        controller.EnsureStarted();

        controller.Muted = true;
        controller.Play(SfxCueId.Attack);

        Assert.Empty(_played);
    }

    [Fact]
    public void AMutedPlayBeforeTheStartDoesNotStartPlayback()
    {
        SfxController controller = NewController();
        controller.Muted = true;

        controller.Play(SfxCueId.Attack);

        Assert.Equal(0, _starts);
    }

    [Fact]
    public void UnmutingPlaysAgain()
    {
        SfxController controller = NewController();
        controller.Muted = true;
        controller.Play(SfxCueId.Attack);

        controller.Muted = false;
        controller.Play(SfxCueId.Damage);

        Assert.Equal([SfxCueId.Damage], _played);
    }

    [Fact]
    public void AFailingStartIsAttemptedOnceAcrossEveryLaterPlay()
    {
        _startFailure = _bakeFailure;
        SfxController controller = NewController();

        controller.EnsureStarted();
        PlayEveryCueTwice(controller);
        controller.EnsureStarted();

        Assert.Equal(1, _starts);
        Assert.Equal(1, _displayReads);
    }

    [Fact]
    public void AFailingStartIsReportedExactlyOnceWithItsCause()
    {
        _startFailure = _bakeFailure;
        SfxController controller = NewController();

        controller.EnsureStarted();
        PlayEveryCueTwice(controller);

        Assert.Same(_bakeFailure, Assert.Single(_reported));
    }

    [Fact]
    public void AfterAFailingStartNoPlayThrowsOrReachesAnOutput()
    {
        _startFailure = _bakeFailure;
        SfxController controller = NewController();

        Exception? thrown = Record.Exception(() =>
        {
            controller.EnsureStarted();
            PlayEveryCueTwice(controller);
        });

        Assert.Null(thrown);
        Assert.Empty(_played);
    }

    [Fact]
    public void AStartThatFailsOnThePlayThatTriggersItThrowsNothingAndIsReported()
    {
        _startFailure = _bakeFailure;
        SfxController controller = NewController();

        Exception? thrown = Record.Exception(() => controller.Play(SfxCueId.UiClick));

        Assert.Null(thrown);
        Assert.Single(_reported);
        Assert.Empty(_played);
    }

    /// <summary>A catch narrowed to the type a failed bake usually throws would let these into the game.</summary>
    [Theory]
    [InlineData(typeof(NotSupportedException))]
    [InlineData(typeof(KeyNotFoundException))]
    public void AStartFailingWithAnyExceptionTypeIsReportedOnceAndLeavesTheSessionSilent(Type failureType)
    {
        var failure = (Exception)Activator.CreateInstance(failureType, "The start failed.")!;
        _startFailure = failure;
        SfxController controller = NewController();

        Exception? thrown = Record.Exception(() =>
        {
            controller.EnsureStarted();
            PlayEveryCueTwice(controller);
        });

        Assert.Null(thrown);
        Assert.Equal(1, _starts);
        Assert.Same(failure, Assert.Single(_reported));
        Assert.Empty(_played);
    }

    [Fact]
    public void PlaysAloneStartPlaybackOnce()
    {
        SfxController controller = NewController();

        PlayEveryCueTwice(controller);

        Assert.Equal(1, _starts);
        Assert.Equal(2 * SfxCueTable.All.Length, _played.Count);
    }

    [Fact]
    public void AFailingStartReachedOnlyByPlaysIsAttemptedAndReportedOnce()
    {
        _startFailure = _bakeFailure;
        SfxController controller = NewController();

        PlayEveryCueTwice(controller);

        Assert.Equal(1, _starts);
        Assert.Single(_reported);
    }

    [Fact]
    public void AStartThatSucceedsReportsNothing()
    {
        SfxController controller = NewController();

        controller.EnsureStarted();
        controller.Play(SfxCueId.Attack);

        Assert.Empty(_reported);
    }

    private static void PlayEveryCueTwice(SfxController controller)
    {
        for (int round = 0; round < 2; round++)
        {
            foreach (SfxCue cue in SfxCueTable.All)
            {
                controller.Play(cue.Id);
            }
        }
    }

    private SfxController NewController() => new(ReadDisplayServer, StartOutput, _reported.Add);

    private string ReadDisplayServer()
    {
        _displayReads++;
        return _displayServer;
    }

    private RecordingOutput StartOutput()
    {
        _starts++;
        if (_startFailure is not null)
        {
            throw _startFailure;
        }

        return new RecordingOutput(_played);
    }

    private sealed class RecordingOutput(List<SfxCueId> played) : ISfxOutput
    {
        public void Play(SfxCueId id) => played.Add(id);
    }
}
