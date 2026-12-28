namespace BenchTests.Process;

[TestClass]
public class Create
{
    [TestMethod]
    public async Task CreateProcess()
    {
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

                ldx #$ff
                txs

                lda #1
                sta RAM_BANK
                sta IEN
                stz CTRL

                jsr bench_memory:initialise
                jsr bench_scheduler:initialise
                jsr bench_process:initialise

                lda #02 ; main bank is #2

                stp

                jsr bench_process:createprocess
                
                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x01) // process ID
            .Is(Registers.X, 0x04) // stack block
            .Is(Registers.Y, 0x05) // data block
            .Is(CpuFlags.Carry, false) // no error
            // allocated blocks
            .Is(MemoryAreas.BankedRam, 0x01a004, 1) // block 4 allocated to process 1
            .Is(MemoryAreas.BankedRam, 0x01a005, 1) // block 5 allocated to process 1
            // process data
            .Is(MemoryAreas.BankedRam, 0x01a404, 2) // process primary bank 2
            .Is(MemoryAreas.BankedRam, 0x01a406, 4) // block 4 is stack block
            .Is(MemoryAreas.BankedRam, 0x01a407, 5) // block 5 is data block
            // temp variables
            .CanChange("bench_process:offset", 2) // temp variables
            .CanChange("bench_zp:scratch") // ZP temp variables
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();
    }
}