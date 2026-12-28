namespace BenchTests.Scheduler;

[TestClass]
public class TwoNormal
{ 
    [TestMethod]
    public async Task Get()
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

                lda #03 ; main bank is #3
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process

                jsr bench_scheduler:reset
                
                stp

                jsr bench_scheduler:get_next_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x01) // Process 1 is next
            .Is("bench_scheduler:state", 0x01) // looking at 'normal' processes
            .Is("bench_scheduler:process_toreturn", 0x01) // current process
            .Is("bench_scheduler:process_index", 0x02) // index to look from next time
            .Is("bench_scheduler:process_count", 0x0e) // number of processes to check before looping, 16-2
            .Is("bench_scheduler:realtime_count", 0x00) // all realtime processes have been checked
            .CanChange(Registers.Y)
            .CanChange(Registers.X)
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }

    [TestMethod]
    public async Task GetGet()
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

                lda #03 ; main bank is #3
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process

                stp

                jsr bench_scheduler:get_next_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x02) // Process 1 is next
            .Is("bench_scheduler:state", 0x01) // looking at 'normal' processes
            .Is("bench_scheduler:process_toreturn", 0x02) // current process
            .Is("bench_scheduler:process_index", 0x03) // index to look from next time
            .Is("bench_scheduler:process_count", 0x0d) // number of processes to check before looping, 16-2
            .Is("bench_scheduler:realtime_count", 0x00) // all realtime processes have been checked
            .CanChange(Registers.Y)
            .CanChange(Registers.X)
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }        

    [TestMethod]
    public async Task GetGetGet()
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

                lda #03 ; main bank is #3
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process

                stp

                jsr bench_scheduler:get_next_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x00) // Process 1 is next
            .Is("bench_scheduler:state", 0x01) // looking at 'normal' processes
            .Is("bench_scheduler:process_toreturn", 0x02) // current process
            .Is("bench_scheduler:process_index", 0x00) // index to look from next time
            .Is("bench_scheduler:process_count", 0x00) // number of processes to check before looping, 15-2
            .Is("bench_scheduler:realtime_count", 0x00) // all realtime processes have been checked
            .CanChange(Registers.Y)
            .CanChange(Registers.X)
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }

    [TestMethod]
    public async Task GetGetGetReset()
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

                lda #03 ; main bank is #3
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process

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
            .Is("bench_scheduler:process_index", 0x00) // index to look from next time
            .Is("bench_scheduler:process_count", 0x10) // number of processes to check before looping
            .Is("bench_scheduler:realtime_index", 0x00) // realtime index to check next time
            .Is("bench_scheduler:realtime_count", 0x10) // number of realtime processes to check before looping
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();       
    }    

    [TestMethod]
    public async Task GetGetGetResetGet()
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

                lda #03 ; main bank is #3
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process

                jsr bench_scheduler:reset

                stp

                jsr bench_scheduler:get_next_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x01) // Process 1 is next
            .Is("bench_scheduler:state", 0x01) // looking at 'normal' processes
            .Is("bench_scheduler:process_toreturn", 0x01) // current process
            .Is("bench_scheduler:process_index", 0x02) // index to look from next time
            .Is("bench_scheduler:process_count", 0x0e) // number of processes to check before looping, 16-2
            .Is("bench_scheduler:realtime_count", 0x00) // all realtime processes have been checked
            .CanChange(Registers.Y)
            .CanChange(Registers.X)
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();         
    }    
    
    [TestMethod]
    public async Task GetGetGetResetGetGet()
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

                lda #03 ; main bank is #3
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process

                stp

                jsr bench_scheduler:get_next_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x02) // Process 1 is next
            .Is("bench_scheduler:state", 0x01) // looking at 'normal' processes
            .Is("bench_scheduler:process_toreturn", 0x02) // current process
            .Is("bench_scheduler:process_index", 0x03) // index to look from next time
            .Is("bench_scheduler:process_count", 0x0d) // number of processes to check before looping, 16-2
            .Is("bench_scheduler:realtime_count", 0x00) // all realtime processes have been checked
            .CanChange(Registers.Y)
            .CanChange(Registers.X)
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }        
    
    [TestMethod]
    public async Task GetGetGetResetGetGeGet()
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

                lda #03 ; main bank is #3
                jsr bench_process:createprocess

                ldy #01
                jsr bench_scheduler:enable_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process

                jsr bench_scheduler:reset

                jsr bench_scheduler:get_next_process
                jsr bench_scheduler:get_next_process

                stp

                jsr bench_scheduler:get_next_process

                stp

                ; create procs
                place code
                ").Run();

        run.Run();

        run.Compare()
            .Is(Registers.A, 0x00) // Process 1 is next
            .Is("bench_scheduler:state", 0x01) // looking at 'normal' processes
            .Is("bench_scheduler:process_toreturn", 0x02) // current process
            .Is("bench_scheduler:process_index", 0x00) // index to look from next time
            .Is("bench_scheduler:process_count", 0x00) // number of processes to check before looping, 15-2
            .Is("bench_scheduler:realtime_count", 0x00) // all realtime processes have been checked
            .CanChange(Registers.Y)
            .CanChange(Registers.X)
            .IgnoreNumericCpuFlags()
            .IgnoreVia()
            .IgnoreVera()
            .IgnoreStackHistory()
            .AssertNoOtherChanges();    
    }       
}