#ifndef TUPLE_H
#define TUPLE_H
#include "iterable.h"
#include "object.h"
#include "slice.h"

typedef struct PyList PyList;
typedef struct PyDict PyDict;

extern PyType* tupleType;

//NOTE: Currently an exact copy of PyList apart from Type

typedef struct PyTuple {
    Iterable base;
    int size;
    PyObject** head;
} PyTuple;

void tuple_initType();
PyTuple* tuple_create(int size, ...);
PyObject* tuple_new(PyType* type);
PyObject* tuple_init(PyObject* obj, PyList* args, PyDict* kwargs);
PyTuple* tuple_createFromArray(int size, PyObject** items);
void tuple_append(PyTuple* tuple, PyObject* item);
PyObject* tuple_getItem(PyTuple* tuple, PyObject* indexObj);
PyObject* tuple_next(Iterator* iterator);
PyTuple* tuple_slice(PyTuple* tuple, PySlice* slice);
bool tuple_contains(PyTuple* tuple, PyObject* obj);
PyObject* tuple_concat(PyObject* a, PyObject* b);
PyObject* tuple_multiply(PyObject* a, PyObject* b);
PyObject* tuple_count(PyTuple* tuple, PyObject* value);
PyObject* tuple_index(PyTuple* tuple, PyObject* value, PyObject* start, PyObject* stop);
bool tuple_equals(PyTuple* tuple, PyTuple* other);
void tuple_print(PyTuple* tuple);
PyString* tuple_repr(PyObject* obj);

#endif //TUPLE_H
