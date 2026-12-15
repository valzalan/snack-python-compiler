global call_native

section .text

call_native:
    push rbp
    mov  rbp, rsp

    mov  r10, rcx              ; func
    mov  r11, rdx              ; argc
    mov  rax, r8               ; argv

    ; nstack = max(argc - 4, 0)
    xor  r9d, r9d
    cmp  r11, 4
    jle  .no_stack
    lea  r9, [r11 - 4]
.no_stack:

    ; Reserve 32 bytes of shadow space plus the stack arguments, keeping rsp
    ; 16-byte aligned. argc <= 4 still reserves the shadow space.
    lea  rcx, [r9*8 + 32 + 15]
    and  rcx, -16
    sub  rsp, rcx

    ; argv[4 + i] -> [rsp + 32 + i*8]
    test r9, r9
    jz   .regs
    xor  ecx, ecx
.copy:
    mov  rdx, [rax + rcx*8 + 32]
    mov  [rsp + rcx*8 + 32], rdx
    inc  rcx
    cmp  rcx, r9
    jl   .copy

.regs:                        ; register args, high -> low fall-through
    cmp  r11, 4
    jl   .l3
    mov  r9,  [rax + 24]
.l3:
    cmp  r11, 3
    jl   .l2
    mov  r8,  [rax + 16]
.l2:
    cmp  r11, 2
    jl   .l1
    mov  rdx, [rax + 8]
.l1:
    test r11, r11
    jz   .docall
    mov  rcx, [rax]

.docall:
    call r10
    mov  rsp, rbp
    pop  rbp
    ret