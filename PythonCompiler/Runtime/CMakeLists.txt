cmake_minimum_required(VERSION 3.29.6)
project(Runtime C CXX)

set(CMAKE_C_STANDARD 11)
set(CMAKE_CXX_STANDARD 17)

set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

add_executable(Runtime main.c
        runtime.c
        runtime.h
        map.c
        map.h
        linked_list.c
        linked_list.h
        cpp_test.cpp
)
