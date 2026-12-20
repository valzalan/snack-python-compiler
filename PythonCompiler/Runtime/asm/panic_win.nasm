global panic

extern stopRuntime
extern ExitProcess

section .text

panic:
    ; 32 bytes shadow space + 8
    sub  rsp, 40
    call stopRuntime
    ; exit code
    mov  ecx, 1
    call ExitProcess
    ; x86 breakpoint instruction as a sentinel if ExitProcess ever returns
    int3