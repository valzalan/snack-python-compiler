global print
global printInt
global printBool
global printFloat
global printChar
global printUnknown

extern _printf

default rel

; TODO: registers shouldn't be used here?
print:
    ; Save rsp
    ; push rsp
    push r15
    mov r15, rsp
    ; Align to 16 byte boundary
    and rsp, -16
    call _printf
    ; Restore rsp
    ; pop rsp
    mov rsp, r15
    pop r15
    ret

printInt:
    mov rsi, rdi
    lea rdi, [printfIntFormat]
    call print
    ret
    
printChar:
    mov rsi, rdi
    lea rdi, [printfCharFormat]
    call print
    ret
    
printFloat:
    cvtss2sd xmm0, xmm0
    ; Tell printf to pick up one float arg in xmm0
    mov al, 1
    lea rdi, [printfFloatFormat]
    call print
    ret

printBool:
    cmp rdi, 0
    je .false
    lea rdi, [boolTrue]
    call print
    jmp .done
.false:
    lea rdi, [boolFalse]
    call print
.done:
    ret
    
printUnknown:
    cmp rsi, 0
    je .printInt
    cmp rsi, 1
    je .printFloat
    cmp rsi, 2
    je .printBool
;    Fallback to general print?
    call print
.printInt:
    call printInt
    ret
.printFloat:
    call printFloat
    ret
.printBool:
    call printBool
    ret

    
section .data
    printfIntFormat: db "%d", 0
    printfCharFormat: db "%c", 0
    printfFloatFormat: db "%f", 0
    boolTrue: db "True", 0
    boolFalse: db "False", 0