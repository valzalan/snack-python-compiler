cmake_minimum_required(VERSION 3.29.6)
project(Runtime C)

set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)

add_executable(Runtime main.c
        runtime.c
        runtime.h
        map.c
        map.h
        pyList.c
        pyList.h
        pyObj.h
        pyType.h
        iterator.c
        iterator.h
        range.c
        range.h
)
