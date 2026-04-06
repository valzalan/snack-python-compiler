#include "pyList.h"

#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>

PyList* pyList_create(int size, ...) {
    PyList* list = malloc(sizeof(PyList));
    list->base.type = LIST;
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

void pyList_setItem(PyList* list, PyObj* indexObj, PyObj* item) {
    if (indexObj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }

    int index = indexObj->intValue;
    if (index < 0) {
        index = list->size + index;
    }
    if (index < 0 || index >= list->size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }

    list->head[index] = item;
}

PyObj* pyList_getItem(PyList* list, PyObj* indexObj) {
    if (indexObj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }

    int index = indexObj->intValue;
    if (index < 0) {
        index = list->size + index;
    }
    if (index < 0 || index >= list->size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    return list->head[index];
}

PyObj* list_next(Iterator* iterator, PyList* list) {
    if (iterator->location < list->size) {
        return list->head[iterator->location++];
    }
    return NULL;
}