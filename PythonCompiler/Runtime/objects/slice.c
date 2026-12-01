#include <stdio.h>
#include <stdarg.h>
#include <stdlib.h>
#include "slice.h"
#include "extern.h"
#include "int.h"
#include "runtime.h"
#include "util.h"

PyType* sliceType;

PyType* slice_createType() {
    PyType* type = type_create("slice", 1, objType);
    inheritFrom(type, objType);
    type->_new = slice_new;
    type->init = slice_init;
    return type;
}

PySlice* slice_create(int argc, ...) {
    PySlice* result = calloc(1, sizeof(PySlice));
    result->base.typeTag = SLICE;
    result->base.type = sliceType;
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

PyObject* slice_new(PyType* type) {
    debugPrint("slice_new()\n");
    PySlice* slice = calloc(1, sizeof(PySlice));
    slice->base.typeTag = SLICE;
    slice->base.type = sliceType;
    debugPrint("result: %p\n", slice);
    return slice;
}

// class slice(stop, /)
// class slice(start, stop, step=None, /)
PyObject* slice_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("slice_init(obj: %p, args: %p, kwargs: %p)", obj, args, kwargs);
    checkArgCount(args, 1, 3);
    PySlice* slice = (PySlice*) obj;
    if (args->size == 1) {
        slice->start = noneObject;
        slice->stop = args->head[0];
        slice->step = noneObject;
    }
    if (args->size == 2) {
        slice->start = args->head[0];
        slice->stop = args->head[1];
        slice->step = noneObject;
    }
    if (args->size == 3) {
        slice->start = args->head[0];
        slice->stop = args->head[1];
        slice->step = args->head[2];
    }
    return slice;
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