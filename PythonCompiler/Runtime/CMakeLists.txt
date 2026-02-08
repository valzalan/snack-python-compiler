cmake_minimum_required(VERSION 3.29.6)
project(Runtime C)

set(CMAKE_C_STANDARD 11)

add_executable(Runtime main.c
        runtime.c
        runtime.h
        map.c
        map.h
        linked_list.c
        linked_list.h
)
