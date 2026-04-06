#!/usr/bin/env bash

rm -f Build/*.o &&

nasm -f macho64 Include/print.nasm -o Build/print.o &&
nasm -f macho64 Include/panic.nasm -o Build/panic.o &&
nasm -f macho64 Build/program.nasm -o Build/program.o &&

gcc -c Runtime/runtime.c -o Build/runtime.o &&
gcc -c Runtime/map.c -o Build/map.o &&
gcc -c Runtime/pyList.c -o Build/pyList.o &&
gcc -c Runtime/iterator.c -o Build/iterator.o &&
gcc -c Runtime/range.c -o Build/range.o &&

gcc -ggdb -O0 -arch x86_64 -o Build/program Build/*.o
