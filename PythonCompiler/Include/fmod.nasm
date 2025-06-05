global fmod

extern _trunc

;TODO: CHECK
fmod:
    push        rbp
    mov         rbp, rsp
    sub         rsp, 16
    movss       DWORD [rbp-4], xmm0
    movss       DWORD [rbp-8], xmm1
    pxor        xmm2, xmm2
    cvtss2sd    xmm2, DWORD [rbp-4]
    movsd       QWORD [rbp-16], xmm2
    movss       xmm0, DWORD [rbp-4]
    divss       xmm0, DWORD [rbp-8]
    pxor        xmm3, xmm3
    cvtss2sd    xmm3, xmm0
    movq        rax, xmm3
    movq        xmm0, rax
    call        _trunc
    pxor        xmm1, xmm1
    cvtss2sd    xmm1, DWORD [rbp-8]
    mulsd       xmm0, xmm1
    movsd       xmm1, QWORD [rbp-16]
    subsd       xmm1, xmm0
    pxor        xmm0, xmm0
    cvtsd2ss    xmm0, xmm1
    leave
    ret