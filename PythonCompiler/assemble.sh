#!/usr/bin/env bash

build() {
    local is_debug=$1
    if [ "$is_debug" = "true" ]; then
        local out_dir="Build/debug"
        local c_debug_flag="-DDEBUG=true"
    else
        local out_dir="Build"
        local c_debug_flag="-DDEBUG=false"
    fi

    mkdir -p "$out_dir"
    rm -f "$out_dir"/*.o

    nasm -f macho64 Include/print.nasm -o "$out_dir/print.o"
    nasm -f macho64 Include/panic.nasm -o "$out_dir/panic.o"
    nasm -f macho64 Include/call_native.nasm -o "$out_dir/call_native.o"
    nasm -f macho64 Build/program.nasm -o "$out_dir/program.o"

    # Compile runtime c files to object files
    for file in Runtime/*.c; do
        # Skip main.c
        if [[ "$(basename "$file")" == "main.c" ]]; then
            continue
        fi

        filename=$(basename "$file" .c)
        gcc -arch x86_64 $c_debug_flag -c "$file" -o "$out_dir/$filename.o"
    done

    # Link everything into the final binary
    gcc -ggdb -O0 -arch x86_64 -o "$out_dir/program" "$out_dir"/*.o
}

# Build debug version
build true
# Build normal version
build false
