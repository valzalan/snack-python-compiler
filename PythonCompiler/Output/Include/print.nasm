global print
global printInt
global printBool

extern _printf

print:
    sub rsp, 16
    call _printf
    add rsp, 16
    ret

printInt:
    mov rsi, rdi
    lea rdi, [printfIntFormat]
    sub rsp, 16
    call _printf
    add rsp, 16
    ret

printBool:
    cmp rdi, 0
    je .false
    lea rdi, [boolTrue]
    sub rsp, 16
    call _printf
    add rsp, 16
    jmp .done
.false:
    lea rdi, [boolFalse]
    sub rsp, 16
    call _printf
    add rsp, 16
.done:
    ret
    
section .data
default rel
    printfIntFormat: db "%d", 10, 0
    boolTrue: db "True", 10, 0
    boolFalse: db "False", 10, 0