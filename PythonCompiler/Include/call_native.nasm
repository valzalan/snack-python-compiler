global _call_native

section .text
; PyObject* call_native(void* func, int64_t argc, PyObject** argv)
; rdi=func, rsi=argc, rdx=argv.
_call_native:
    push rbp
    mov  rbp, rsp
    mov  r10, rdi
    mov  r11, rsi
    mov  rax, rdx

    cmp  r11, 6
    jle  .regs
    mov  rdx, r11
    sub  rdx, 6              ; nstack
    lea  rcx, [rdx*8 + 15]
    and  rcx, -16            ; reserve = round_up(nstack*8, 16)
    sub  rsp, rcx
    xor  rcx, rcx
.copy:                        ; argv[6+i] -> [rsp + i*8]
    mov  r8, [rax + rcx*8 + 48]
    mov  [rsp + rcx*8], r8
    inc  rcx
    cmp  rcx, rdx
    jl   .copy
.regs:                        ; load 6 registers, high->low fall-through
    cmp  r11, 6
    jae  .l6
    cmp  r11, 5
    je   .l5
    cmp  r11, 4
    je   .l4
    cmp  r11, 3
    je   .l3
    cmp  r11, 2
    je   .l2
    cmp  r11, 1
    je   .l1
    jmp  .docall             ; argc == 0
.l6: mov  r9,  [rax + 40]
.l5: mov  r8,  [rax + 32]
.l4: mov  rcx, [rax + 24]
.l3: mov  rdx, [rax + 16]
.l2: mov  rsi, [rax + 8]
.l1: mov  rdi, [rax]
.docall:
    call r10
    mov  rsp, rbp
    pop  rbp
    ret