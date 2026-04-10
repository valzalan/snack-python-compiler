#ifndef ITERABLE_H
#define ITERABLE_H

#include "object.h"

typedef struct Iterator Iterator;

typedef struct Iterable {
    PyObject base;
    PyObject* (*next)(Iterator*);
} Iterable;

#endif //ITERABLE_H
