#!/usr/bin/env bash

rm -f Build/*.o &&

nasm -f macho64 Include/print.nasm -o Build/print.o &&
nasm -f macho64 Include/panic.nasm -o Build/panic.o &&
nasm -f macho64 Build/program.nasm -o Build/program.o &&

# Compile runtime c files to object files
for file in Runtime/*.c; do
    # Skip main.c
    if [[ "$(basename "$file")" == "main.c" ]]; then
        continue
    fi

    filename=$(basename "$file" .c)
    gcc -c "$file" -o "Build/$filename.o" || exit 1
done

gcc -ggdb -O0 -arch x86_64 -o Build/program Build/*.o
