#!/bin/bash
nasm -f macho64 Include/print.nasm &&
nasm -f macho64 Tests/test.nasm &&
gcc -ggdb -O0 -arch x86_64 -o Tests/test Tests/test.o Include/print.o