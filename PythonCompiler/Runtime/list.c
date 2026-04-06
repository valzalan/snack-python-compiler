#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>
#include "list.h"
#include "extern.h"

PyList* list_create(int size, ...) {
    PyList* list = malloc(sizeof(PyList));
    list->base.type = LIST;
    list->head = malloc(sizeof(PyObject*) * size);
    list->size = size;
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        list->head[i] = va_arg(args, PyObject*);
    }
    va_end(args);
    return list;
}

void list_append(PyList* list, PyObject* item) {
    list->head = realloc(list->head, list->size + sizeof(PyObject*));
    list->size++;
    list->head[list->size - 1] = item;
}

int convertToIndex(PyObject* obj, int size) {
    if (obj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }
    int index = obj->intValue;
    if (index < 0) {
        index = size + index;
    }
    if (index < 0 || index >= size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    return index;
}

void list_setItem(PyList* list, PyObject* indexObj, PyObject* item) {
    int index = convertToIndex(indexObj, list->size);
    list->head[index] = item;
}

PyObject* list_getItem(PyList* list, PyObject* indexObj) {
    int index = convertToIndex(indexObj, list->size);
    return list->head[index];
}

PyObject* list_next(Iterator* iterator, PyList* list) {
    if (iterator->location < list->size) {
        return list->head[iterator->location++];
    }
    return NULL;
}