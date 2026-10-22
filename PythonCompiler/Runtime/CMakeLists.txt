cmake_minimum_required(VERSION 3.29.6)

set(CMAKE_OSX_ARCHITECTURES x86_64)

project(Runtime C ASM_NASM)

set(CMAKE_C_STANDARD 23)
set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_ASM_NASM_OBJECT_FORMAT macho64)

add_executable(Runtime main.c
        ../Include/call_native.nasm
        ../Include/panic.nasm
        runtime.c
        runtime.h
        map.c
        map.h
        PyTypeEnum.h
        extern.h
        comparison.h
        util.c
        util.h
        cell.c
        cell.h
        objects/list.c
        objects/list.h
        objects/object.c
        objects/object.h
        objects/iterator.c
        objects/iterator.h
        objects/range.c
        objects/range.h
        objects/tuple.c
        objects/tuple.h
        objects/iterable.h
        objects/dict.c
        objects/dict.h
        objects/set.c
        objects/set.h
        objects/type.c
        objects/type.h
        objects/instance.c
        objects/instance.h
        objects/function.c
        objects/function.h
        objects/super.c
        objects/super.h
        objects/method.c
        objects/method.h
        objects/string.c
        objects/string.h
        objects/slice.c
        objects/slice.h
        objects/module.c
        objects/module.h
        modules/builtins.c
        modules/builtins.h
        objects/zip.c
        objects/zip.h
        modules/random.c
        modules/random.h
        modules/copy.c
        modules/copy.h
        objects/type.c
        objects/int.c
        objects/int.h
        objects/float.c
        objects/float.h
        objects/bool.c
        objects/bool.h
)

target_include_directories(Runtime PRIVATE ${CMAKE_CURRENT_SOURCE_DIR})