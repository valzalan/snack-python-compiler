#include <stdio.h>
#include <stdlib.h>
#include <stdarg.h>
#include "runtime.h"
#include "tuple.h"
#include "iterator.h"
#include "util.h"

PyTuple* tuple_create(int size, ...) {
    PyTuple* tuple = malloc(sizeof(PyTuple));
    tuple->base.base.type = TUPLE;
    tuple->size = size;
    tuple->base.next = tuple_next;
    tuple->head = malloc(sizeof(PyObject*) * size);
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        tuple->head[i] = va_arg(args, PyObject*);
    }
    va_end(args);
    return tuple;
}

PyTuple* tuple_createFromArray(int size, PyObject** items) {
    PyTuple* tuple = malloc(sizeof(PyTuple));
    tuple->base.base.type = TUPLE;
    tuple->size = size;
    tuple->base.next = tuple_next;
    tuple->head = malloc(sizeof(PyObject*) * size);
    for (int i = 0; i < size; i++) {
        tuple->head[i] = items[i];
    }
    return tuple;
}

void tuple_append(PyTuple* tuple, PyObject* item) {
    tuple->head = realloc(tuple->head, (tuple->size + 1) * sizeof(PyObject*));
    tuple->size++;
    tuple->head[tuple->size - 1] = item;
}

PyObject* tuple_getItem(PyTuple* tuple, PyObject* indexObj) {
    debugPrint("list_getItem(list: %p, indexObj: %p)\n", list, indexObj);
    int index = convertToIndex(indexObj, tuple->size, false);
    return tuple->head[index];
}

PyObject* tuple_next(Iterator* iterator) {
    PyTuple* tuple = (PyTuple*) iterator->iterable;
    if (iterator->location < tuple->size) {
        return tuple->head[iterator->location++];
    }
    return NULL;
}

void tuple_print(PyTuple* tuple) {
    printf("(");
    for(int i = 0; i < tuple->size; i++) {
        if (i > 0) printf(", ");
        printPyObject(tuple->head[i], true);
    }
    printf(")");
}
