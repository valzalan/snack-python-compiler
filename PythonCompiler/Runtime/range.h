#ifndef RANGE_H
#define RANGE_H
#include "iterator.h"
#include "pyObj.h"

typedef struct Range {
    PyObj base;
    int start;
    int stop;
    int step;
} Range;

Range* range_create(int argc, ...);
PyObj* range_next(Iterator* iterator, Range* range);

#endif //RANGE_H
