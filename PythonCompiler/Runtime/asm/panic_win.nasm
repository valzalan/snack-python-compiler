global panic

extern stopRuntime
extern ExitProcess

section .text

panic:
    sub  rsp, 40               ; 32 bytes shadow space + 8
    call stopRuntime
    mov  ecx, 1                ; exit status
    call ExitProcess
    int3                       ; x86 breakpoint instruction as a sentinel if ExitProcess ever returns