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
Range* range_slice(Range* range, PyObject* start, PyObject* end, PyObject* step);
void range_print(Range* range);

#endif //RANGE_H
