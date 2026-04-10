#ifndef RANGE_H
#define RANGE_H

#include "iterable.h"
#include "iterator.h"
#include "object.h"

typedef struct Range {
    Iterable base;
    int start;
    int stop;
    int step;
} Range;

Range* range_create(int argc, ...);
PyObject* range_next(Iterator* iterator);

#endif //RANGE_H
