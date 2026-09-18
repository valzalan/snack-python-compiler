#ifndef ITERATOR_H
#define ITERATOR_H

#include "iterable.h"
#include "object.h"

struct Iterator {
    PyObject base;
    Iterable* iterable;
    int location;
};

Iterator* iterator_create(Iterable* iterable);
PyObject* iterator_next(Iterator* iterator);
void iterator_print(Iterator* iterator);

#endif //ITERATOR_H
