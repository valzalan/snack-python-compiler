#!/bin/bash
nasm -f macho64 Include/print.nasm &&
nasm -f macho64 Tests/test.nasm &&
gcc -c Runtime/runtime.c -o Include/runtime.o &&
gcc -c Runtime/map.c -o Include/map.o &&
gcc -c Runtime/linked_list.c -o Include/linked_list.o &&
gcc -ggdb -O0 -arch x86_64 -o Tests/test Tests/test.o Include/print.o Include/runtime.o Include/map.o Include/linked_list.o