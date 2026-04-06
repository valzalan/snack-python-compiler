#ifndef ITERATOR_H
#define ITERATOR_H

#include "object.h"

typedef struct Iterator {
    PyObject* iterable;
    int location;
} Iterator;

Iterator* iterator_create(PyObject* iterable);
PyObject* iterator_next(Iterator* iterator);

#endif //ITERATOR_H
