#include "pyList.h"

#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>

PyList* createPyList(int size, ...) {
    PyList* list = malloc(sizeof(PyList));
    list->head = malloc(sizeof(PyObj*) * size);
    list->size = size;
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        list->head[i] = va_arg(args, PyObj*);
    }
    va_end(args);
    return list;
}

void pyList_append(PyList* list, PyObj* item) {
    list->head = realloc(list->head, list->size + sizeof(PyObj*));
    list->size++;
    list->head[list->size - 1] = item;
}

void pyList_setItem(PyList* list, int index, PyObj* item) {
    if (index < 0) {
        index = list->size + index;
    }
    if (index < 0 || index >= list->size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    list->head[index] = item;
}

PyObj* pyList_getItem(PyList* list, int index) {
    if (index < 0) {
        index = list->size + index;
    }
    if (index < 0 || index >= list->size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    return list->head[index];
}