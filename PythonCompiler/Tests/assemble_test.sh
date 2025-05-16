#!/bin/bash
nasm -f macho64 Include/print.nasm &&
gcc -c Include/power.c -o Include/power.o &&
nasm -f macho64 Tests/test.nasm &&
gcc -ggdb -O0 -arch x86_64 -o Tests/test Tests/test.o Include/power.o Include/print.o