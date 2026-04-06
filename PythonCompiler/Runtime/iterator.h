#ifndef ITERABLE_H
#define ITERABLE_H

#include "pyObj.h"

typedef struct Iterator {
    PyObj* iterable;
    int location;
} Iterator;

Iterator* iterator_create(PyObj* iterable);
PyObj* iterator_next(Iterator* iterator);

#endif //ITERABLE_H
