global _panic

extern _stopRuntime

section .text

_panic:
    call _stopRuntime
    ; The exit system call is 1.
    ; In macOS x86-64, this becomes 0x2000001.
    mov rax, 0x2000001
    ; The first argument (status code) goes in rdi.
    mov rdi, 1
    syscall