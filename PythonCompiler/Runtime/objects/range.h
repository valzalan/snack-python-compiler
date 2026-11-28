#ifndef RANGE_H
#define RANGE_H

#include "iterable.h"
#include "object.h"
#include "slice.h"

extern PyType* rangeType;

//TODO: Rename to PyRange? Weeeell. It has ints as fields. keep it. This might become similar to PySlice later?
typedef struct Range {
    Iterable base;
    int start;
    int stop;
    int step;
} Range;

Range* range_create(int argc, ...);
PyType* range_createType();
PyObject* range_new(PyType* type);
PyObject* range_init(PyObject* obj, PyList* args, PyDict* kwargs);
PyObject* range_next(Iterator* iterator);
Range* range_slice(Range* range, PySlice* slice);
int64_t range_length(Range* range);
PyObject* range_getItem(Range* range, PyObject* indexObj);
bool range_equals(Range* range, Range* other);
bool range_contains(Range* range, PyObject* obj);
void range_print(Range* range);

#endif //RANGE_H
