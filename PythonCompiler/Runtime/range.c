#include "range.h"

#include <stdarg.h>
#include <stdlib.h>
#include "runtime.h"

Range* range_create(int argc, ...) {
    Range* range = malloc(sizeof(Range));
    range->base.type = RANGE;
    va_list args;
    va_start(args, argc);
    if (argc == 1) {
        range->start = 0;
        range->stop = intCast(va_arg(args, PyObj*));
        range->step = 1;
    }
    if (argc == 2) {
        range->start = intCast(va_arg(args, PyObj*));
        range->stop = intCast(va_arg(args, PyObj*));
        range->step = 1;
    }
    if (argc == 3) {
        range->start = intCast(va_arg(args, PyObj*));
        range->stop = intCast(va_arg(args, PyObj*));
        range->step = intCast(va_arg(args, PyObj*));
    }
    va_end(args);
    return range;
}

PyObj* range_next(Iterator* iterator, Range* range) {
    int value = range->start + iterator->location * range->step;
    if (range->step > 0) {
        if (value < range->stop) {
            iterator->location++;
            return boxInt(value);
        }
        return NULL;
    }
    if (value > range->stop) {
        iterator->location++;
        return boxInt(value);
    }
    return NULL;
}