namespace BenchTests.Scheduler;

[TestClass]
public class Initialise
{ 
    [TestMethod]
    public async Task EnableProcess()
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
                jsr bench_process:createprocess

                ldy #02 ; required frame count for this process
                
                stp

                jsr bench_scheduler:enable_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(MemoryAreas.BankedRam, 0x01a204, 0x01) // 1 frame until wake
            .Is(MemoryAreas.BankedRam, 0x01a205, 0x02) // call every 2 frames
            .Is(MemoryAreas.BankedRam, 0x01a207, 0x00) // is active
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }

    [TestMethod]
    public async Task Reset()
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
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process
                
                stp

                jsr bench_scheduler:reset

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .CanChange(Registers.A)
            .Is("bench_scheduler:state", 0x00) // looking at 'realtime' processes
            .Is("bench_scheduler:process_count", 0x10) // number of normal processes to check before looping
            .Is("bench_scheduler:realtime_count", 0x10) // number of realtime processes to check before looping
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }    

    [TestMethod]
    public async Task ResetGet()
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
                
                jsr bench_scheduler:reset

                clc

                stp

                jsr bench_scheduler:get_next_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x00)
            .CanChange(Registers.X)
            .Is("bench_scheduler:state", 0x01) // looking at normal processes
            .Is("bench_scheduler:process_index", 0x00) // normal process index
            .Is("bench_scheduler:process_count", 0x00) // number of normal processes to check before looping
            .Is("bench_scheduler:realtime_index", 0x00) // realtime index
            .Is("bench_scheduler:realtime_count", 0x00) // realtime count
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }        
}