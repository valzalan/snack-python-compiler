#!/usr/bin/env bash

rm -f Build/*.o &&

nasm -f macho64 Include/print.nasm -o Build/print.o &&
nasm -f macho64 Include/panic.nasm -o Build/panic.o &&
nasm -f macho64 Build/program.nasm -o Build/program.o &&

gcc -c Runtime/runtime.c -o Build/runtime.o &&
gcc -c Runtime/map.c -o Build/map.o &&
gcc -c Runtime/list.c -o Build/list.o &&
gcc -c Runtime/dict.c -o Build/dict.o &&
gcc -c Runtime/tuple.c -o Build/tuple.o &&
gcc -c Runtime/set.c -o Build/set.o &&
gcc -c Runtime/iterator.c -o Build/iterator.o &&
gcc -c Runtime/range.c -o Build/range.o &&
gcc -c Runtime/object.c -o Build/object.o &&
gcc -c Runtime/util.c -o Build/util.o &&
gcc -c Runtime/class.c -o Build/class.o &&

gcc -ggdb -O0 -arch x86_64 -o Build/program Build/*.o
