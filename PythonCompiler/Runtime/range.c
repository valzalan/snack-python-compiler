#include <stdarg.h>
#include <stdlib.h>
#include <stdio.h>
#include "range.h"
#include "runtime.h"

Range* range_create(int argc, ...) {
    debugPrint("range_create(argc: %d)\n", argc);
    Range* range = malloc(sizeof(Range));
    range->base.base.type = RANGE;
    range->base.next = range_next;
    va_list args;
    va_start(args, argc);
    if (argc == 1) {
        range->start = 0;
        range->stop = pyObject_cast_int(va_arg(args, PyObject*));
        range->step = 1;
    }
    if (argc == 2) {
        range->start = pyObject_cast_int(va_arg(args, PyObject*));
        range->stop = pyObject_cast_int(va_arg(args, PyObject*));
        range->step = 1;
    }
    if (argc == 3) {
        range->start = pyObject_cast_int(va_arg(args, PyObject*));
        range->stop = pyObject_cast_int(va_arg(args, PyObject*));
        range->step = pyObject_cast_int(va_arg(args, PyObject*));
    }
    va_end(args);
    debugPrint("result: %p\n", range);
    return range;
}

PyObject* range_next(Iterator* iterator) {
    Range* range = iterator->iterable;
    int value = range->start + iterator->location * range->step;
    if (range->step > 0) {
        if (value < range->stop) {
            iterator->location++;
            return pyObject_create_int(value);
        }
        return NULL;
    }
    if (value > range->stop) {
        iterator->location++;
        return pyObject_create_int(value);
    }
    return NULL;
}