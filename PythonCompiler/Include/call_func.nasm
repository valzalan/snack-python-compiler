global _call_func

section .text
; PyObject* call_func(void* func, int64_t argc, PyObject** argv)
; SysV: rdi=code, rsi=argc, rdx=argv.  No ">=6 slots" requirement.
_call_func:
    push rbp
    mov  rbp, rsp
    mov  r10, rdi            ; func ptr
    mov  r11, rsi            ; argc
    mov  rax, rdx            ; argv -> rax (a NON-arg scratch reg; see note)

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
.regs:                        ; load EXACTLY min(argc,6) registers, high->low fall-through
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