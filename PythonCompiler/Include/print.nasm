global print
global printInt
global printBool
global printFloat
global printChar
global printUnknown

extern _printf

default rel

; The invariant you can rely on (SysV x86-64 ABI, macOS)
; At every function entry:
; rsp % 16 == 8
; Why?
; The caller aligns rsp to 16
; call pushes an 8-byte return address
; So regardless of who called you or from where, this is always true for a correctly-written program.

; On SysV x86-64:
; At function entry: rsp % 16 == 8
; Before every call: rsp % 16 == 0
; Therefore: subtract 8 unless you already did an odd number of pushes

print:
    push rbp
    mov rbp, rsp
    call _printf

    ; Print newline
    mov rsi, 10
    lea rdi, [printfCharFormat]
    ; Tell printf to NOT pick up any float args in xmm0
    mov al, 0
    call _printf

    mov rsp, rbp
    pop rbp
    ret

printInt:
    push rbp
    mov rbp, rsp
    mov rsi, rdi
    lea rdi, [printfIntFormat]
    ; Tell printf to NOT pick up any float args in xmm0
    mov al, 0
    call print
    mov rsp, rbp
    pop rbp
    ret
    
printChar:
    push rbp
    mov rbp, rsp
    mov rsi, rdi
    lea rdi, [printfCharFormat]
    ; Tell printf to NOT pick up any float args in xmm0
    mov al, 0
    call print
    mov rsp, rbp
    pop rbp
    ret
    
printFloat:
    push rbp
    mov rbp, rsp
    cvtss2sd xmm0, xmm0
    lea rdi, [printfFloatFormat]
    ; Tell printf to pick up one float arg in xmm0
    mov al, 1
    call print
    mov rsp, rbp
    pop rbp
    ret

printBool:
    push rbp
    mov rbp, rsp
    cmp rdi, 0
    ; Tell printf to NOT pick up any float args in xmm0
    mov al, 0
    je .false
    lea rdi, [boolTrue]
    call print
    jmp .done
.false:
    lea rdi, [boolFalse]
    call print
.done:
    mov rsp, rbp
    pop rbp
    ret
    
printUnknown:
    push rbp
    mov rbp, rsp
    cmp rsi, 0
    je .printInt
    cmp rsi, 1
    je .printFloat
    cmp rsi, 2
    je .printBool
    ; Fallback to general print?
    call print
    mov rsp, rbp
    pop rbp
.printInt:
    ; Tell printf to NOT pick up any float args in xmm0
    mov al, 0
    call printInt
    mov rsp, rbp
    pop rbp
    ret
.printFloat:
    call printFloat
    mov rsp, rbp
    pop rbp
    ret
.printBool:
    ; Tell printf to NOT pick up any float args in xmm0
    mov al, 0
    call printBool
    mov rsp, rbp
    pop rbp
    ret
    
section .data
    printfIntFormat: db "%d", 0
    printfCharFormat: db "%c", 0
    printfFloatFormat: db "%f", 0
    boolTrue: db "True", 0
    boolFalse: db "False", 0