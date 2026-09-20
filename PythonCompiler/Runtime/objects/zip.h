#ifndef ZIP_H
#define ZIP_H
#include "tuple.h"
#include "iterator.h"
#include "list.h"

typedef struct Zip {
    Iterable base;
    PyList* iters;
    bool strict;
} Zip;

Zip* zip_create(PyTuple* iterables, PyObject* strict);
PyObject* zip_next(Iterator* iter);
void zip_print(Zip* zip);

#endif //ZIP_H
