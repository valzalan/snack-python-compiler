cmake_minimum_required(VERSION 3.29.6)

set(CMAKE_OSX_ARCHITECTURES x86_64)

project(Runtime C ASM_NASM)

set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_ASM_NASM_OBJECT_FORMAT macho64)

add_executable(Runtime main.c
        ../Include/call_native.nasm
        ../Include/panic.nasm
        runtime.c
        runtime.h
        map.c
        map.h
        list.c
        list.h
        object.h
        pytype.h
        iterator.c
        iterator.h
        range.c
        range.h
        object.c
        extern.h
        comparison.h
        tuple.c
        tuple.h
        iterable.h
        dict.c
        dict.h
        set.c
        set.h
        util.c
        util.h
        class.c
        class.h
        instance.c
        instance.h
        function.c
        function.h
        cell.c
        cell.h
        super.c
        super.h
        method.c
        method.h
        strings.c
        strings.h
        slice.c
        slice.h
        module.c
        module.h
)
