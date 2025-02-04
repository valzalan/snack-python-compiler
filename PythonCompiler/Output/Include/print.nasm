global print
global printInt
global printBool

extern _printf

print:
    ; Save rsp
    mov rbx, rsp
    ; Align to 16 byte boundary
    and rsp, -16
    call _printf
    ; Restore rsp
    mov rsp, rbx
    ret

printInt:
    mov rsi, rdi
    lea rdi, [printfIntFormat]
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
    
section .data
default rel
    printfIntFormat: db "%d", 10, 0
    boolTrue: db "True", 10, 0
    boolFalse: db "False", 10, 0