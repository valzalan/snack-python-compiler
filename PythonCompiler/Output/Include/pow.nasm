global pow

pow:
    push rbp
    mov rbp, rsp
    ; get room for our local storage
    sub rsp, 8
    ; store current result
    mov [rbp-8], rdi

;TODO: Check
.loop:
    ; if the power is 1, we are done
    cmp rsi, 1
    je .end
    ; if the base is 1 we are also done
    cmp rdi, 1
    je .end
    ; move the current result into rax
    mov rax, [rbp-8]
    ; multiply the current result by the base number
    imul rax, rsi
    ; store the current result
    mov [rbp-8], rax
    ; decrease the power
    dec rsi
    ; run for the next power
    jmp .loop

.end: 
    ; return value goes in rax
    mov rax, [rbp-8]
    mov rsp, rbp
    pop rbp
    ret