global _panic

extern _stopRuntime

section .text

_panic:
    call _stopRuntime
    ; macOS x86-64 exit code
    mov rax, 0x2000001
    ; status code
    mov rdi, 1
    syscall