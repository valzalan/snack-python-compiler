#ifndef TUPLE_H
#define TUPLE_H
#include "iterable.h"
#include "object.h"

// NOTE: Currently an exact copy of PyList apart from Type

typedef struct PyTuple {
    Iterable base;
    int size;
    PyObject** head;
} PyTuple;

PyTuple* tuple_create(int size, ...);
PyTuple* tuple_createFromArray(int size, PyObject** items);
void tuple_append(PyTuple* tuple, PyObject* item);
PyObject* tuple_getItem(PyTuple* tuple, PyObject* indexObj);
PyObject* tuple_next(Iterator* iterator);
PyTuple* tuple_slice(PyTuple* tuple, PyObject* start, PyObject* end, PyObject* step);
void tuple_print(PyTuple* tuple);

#endif //TUPLE_H
