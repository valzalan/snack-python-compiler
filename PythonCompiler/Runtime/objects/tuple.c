#include <stdio.h>
#include <stdlib.h>
#include <stdarg.h>
#include "runtime.h"
#include "tuple.h"
#include "iterator.h"
#include "slice.h"
#include "util.h"

//TODO: Can we just reuse the PyList functions here? PyTuple IS just a regular PyList! Think about it sometime.

PyTuple* tuple_create(int size, ...) {
    PyTuple* tuple = malloc(sizeof(PyTuple));
    tuple->base.base.typeTag = TUPLE;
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
    tuple->base.base.typeTag = TUPLE;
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
    debugPrint("tuple_getItem(tuple: %p, indexObj: %p)\n", tuple, indexObj);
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

PyTuple* tuple_slice(PyTuple* tuple, PySlice* slice) {
    debugPrint("tuple_slice(tuple: %p, slice: %p)\n", tuple, slice);

    Slice normal;
    slice_normalize(&normal, tuple->size, slice);

    PyTuple* result = tuple_create(0);

    if (normal.step < 0) {
        for(int i = normal.start; i > normal.stop; i += normal.step) {
            tuple_append(result, tuple->head[i]);
        }
    }
    else {
        for(int i = normal.start; i < normal.stop; i += normal.step) {
            tuple_append(result, tuple->head[i]);
        }
    }

    return result;
}

bool tuple_contains(PyTuple* tuple, PyObject* obj) {
    debugPrint("tuple_contains(tuple: %p, obj: %p)\n", tuple, obj);
    for (int i = 0; i < tuple->size; i++) {
        if (pyObject_cmp(EQ, tuple->head[i], obj)) return true;
    }
    return false;
}

void tuple_print(PyTuple* tuple) {
    printf("(");
    for(int i = 0; i < tuple->size; i++) {
        if (i > 0) printf(", ");
        printPyObject(tuple->head[i], true);
    }
    printf(")");
}
