namespace BenchTests.Scheduler;

/// <summary>
/// Runs the scheduler for a number of frames, and checks each process gets its turn once a frame.
/// </summary>
[TestClass]
public class Frames
{
    [TestMethod]
    public async Task Normal_OnceAFrame()
    {
        var frames = await Run([1, 1], 5);

        foreach (var frame in frames)
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, frame);
    }

    [TestMethod]
    public async Task Normal_EveryProcess_OnceAFrame()
    {
        var frames = await Run(Enumerable.Repeat(1, 15).ToArray(), 5);

        foreach (var frame in frames)
            CollectionAssert.AreEquivalent(Enumerable.Range(1, 15).ToArray(), frame);
    }

    [TestMethod]
    public async Task Realtime_EveryProcess_OnceAFrame()
    {
        var frames = await Run(new int[15], 5);

        foreach (var frame in frames)
            CollectionAssert.AreEquivalent(Enumerable.Range(1, 15).ToArray(), frame);
    }

    [TestMethod]
    public async Task Normal_WaitsItsFrames()
    {
        var frames = await Run([1, 2, 3], 7);

        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7 }, RanIn(frames, 1));
        CollectionAssert.AreEqual(new[] { 1, 3, 5, 7 }, RanIn(frames, 2));
        CollectionAssert.AreEqual(new[] { 1, 4, 7 }, RanIn(frames, 3));
    }

    // a process can take the rest of the frame, so the scheduler isn't asked again until the next. The ones it didn't get
    // to have to run in the frames after
    [TestMethod]
    [DataRow(1, DisplayName = "Normal")]
    [DataRow(0, DisplayName = "Realtime")]
    public async Task FrameOverruns_EveryProcessStillRuns(int required)
    {
        var frames = await Run([required, required], 6, overrunFrame: 2);

        CollectionAssert.AreEqual(new[] { 1 }, frames[1]);

        foreach (var frame in frames.Skip(2))
            CollectionAssert.AreEquivalent(new[] { 1, 2 }, frame);
    }

    private static int[] RanIn(List<int[]> frames, int process) =>
        Enumerable.Range(1, frames.Count).Where(i => frames[i - 1].Contains(process)).ToArray();

    // required is the frame count for each process, zero for realtime. Returns the processes run in each frame, in order.
    private static async Task<List<int[]>> Run(int[] required, int frameCount, int overrunFrame = 0)
    {
        var processes = string.Join("\n", required.Select((r, i) => $@"
                lda #{i + 2} ; main bank
                jsr bench_process:createprocess
                ldy #{r}
                jsr bench_scheduler:enable_process"));

        using var run = await X16Test.Template(@"
                import Globals=""..\..\..\..\..\src\bench\globals.bmasm"";
                import Scheduler=""..\..\..\..\..\src\bench\scheduler.bmasm"";
                import Memory=""..\..\..\..\..\src\bench\memory.bmasm"";
                import Process=""..\..\..\..\..\src\bench\process.bmasm"";
                import Switcher=""..\..\..\..\..\src\bench\switcher.bmasm"";
                .machine CommanderX16R42

                .org $810

                cld
                sei

                lda #1
                sta RAM_BANK
                sta IEN
                stz CTRL

                jsr bench_memory:initialise
                jsr bench_scheduler:initialise
                jsr bench_process:initialise
                " + processes + @"

                .frame:
                stp
                jsr bench_scheduler:reset

                .next:
                jsr bench_scheduler:get_next_process
                stp
                bra next

                ; create procs
                place code
                ").Run();

        var frames = new List<int[]>();
        var frameStart = run.Emulator.Pc;

        for (var frame = 1; frame <= frameCount; frame++)
        {
            var ran = new List<int>();
            run.Emulator.Pc = frameStart;

            while (true)
            {
                run.Run();

                if (run.Emulator.A == 0)
                    break;

                ran.Add(run.Emulator.A);
                Assert.IsTrue(ran.Count <= required.Length, $"Frame {frame} ran too many: {string.Join(", ", ran)}");

                if (frame == overrunFrame)
                    break;
            }

            frames.Add([.. ran]);
        }

        return frames;
    }
}
