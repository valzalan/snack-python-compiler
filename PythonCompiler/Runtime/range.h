#ifndef RANGE_H
#define RANGE_H

#include "iterator.h"
#include "object.h"

typedef struct Range {
    PyObject base;
    int start;
    int stop;
    int step;
} Range;

Range* range_create(int argc, ...);
PyObject* range_next(Iterator* iterator, Range* range);

#endif //RANGE_H
