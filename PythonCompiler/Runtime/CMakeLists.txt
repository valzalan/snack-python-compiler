cmake_minimum_required(VERSION 3.31)
project(Runtime C)

set(CMAKE_C_STANDARD 11)

add_executable(Runtime main.c
        runtime.c
        runtime.h
        map.c
        map.h
        symbol_table.c
        symbol_table.h
        linked_list.c
        linked_list.h
)
