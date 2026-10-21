#include <stdio.h>
#include <stdarg.h>
#include <stdlib.h>
#include "slice.h"
#include "extern.h"
#include "pyInt.h"
#include "runtime.h"
#include "util.h"

PySlice* slice_create(int argc, ...) {
    PySlice* result = malloc(sizeof(PySlice));
    result->base.typeTag = SLICE;
    va_list args;
    va_start(args, argc);
    if (argc == 1) {
        result->start = noneObject;
        result->stop = va_arg(args, PyObject*);
        result->step = noneObject;
    }
    if (argc == 2) {
        result->start = va_arg(args, PyObject*);
        result->stop = va_arg(args, PyObject*);
        result->step = noneObject;
    }
    if (argc == 3) {
        result->start = va_arg(args, PyObject*);
        result->stop = va_arg(args, PyObject*);
        result->step = va_arg(args, PyObject*);
    }
    return result;
}

void slice_normalize(Slice* result, int size, PySlice* slice) {
    debugPrint("normalizeSlice(size: %d, slice: %p)\n", size, slice);

    bool isReverse = slice->step->typeTag == INT && ((PyInt*)slice->step)->value < 0;

    int start = isReverse ? size - 1 : 0;
    if (slice->start->typeTag != NONE) start = convertToIndex(slice->start, size, true);
    result->start = start;

    int stop = isReverse ? -1 : size;
    if (slice->stop->typeTag == INT) {
        //NOTE: Clamping larger values to index would be 1 short, those should stay list->size
        if (((PyInt*)slice->stop)->value < size) {
            stop = convertToIndex(slice->stop, size, true);
        }
    } else if (slice->stop->typeTag != NONE) {
        printf("RUNTIME ERROR: stop must be an integer!\n");
        panic();
    }
    result->stop = stop;

    int step = 1;
    if (slice->step->typeTag == INT) {
        step = ((PyInt*)slice->step)->value;
    } else if (slice->step->typeTag != NONE) {
        printf("RUNTIME ERROR: step must be an integer!\n");
        panic();
    }
    result->step = step;
}

int slice_size_i(int start, int end, int step) {
    return (max(start, end) - min(start, end)) / step;
}

int slice_size(Slice* slice) {
    return slice_size_i(slice->start, slice->stop, slice->step);
}

void slice_print(PySlice* slice) {
    printf("slice(");
    printPyObject(slice->start, false);
    printf(", ");
    printPyObject(slice->stop, false);
    printf(", ");
    printPyObject(slice->step, false);
    printf(")");
}