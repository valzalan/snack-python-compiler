#ifndef ZIP_H
#define ZIP_H
#include "tuple.h"
#include "iterator.h"
#include "list.h"

extern PyType* zipType;

typedef struct Zip {
    Iterable base;
    PyList* iters;
    bool strict;
} Zip;

PyType* zip_createType();
PyObject* zip_new(PyType* type);
PyObject* zip_init(PyObject* obj, PyList* args, PyDict* kwargs);
Zip* zip_create(PyTuple* iterables, PyObject* strict);
PyObject* zip_next(Iterator* iter);
void zip_print(Zip* zip);

#endif //ZIP_H
