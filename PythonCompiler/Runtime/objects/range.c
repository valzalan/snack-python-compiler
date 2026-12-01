#include <stdarg.h>
#include <stdlib.h>
#include <stdio.h>
#include "range.h"
#include "iterator.h"
#include "int.h"
#include "runtime.h"
#include "slice.h"
#include "util.h"

PyType* rangeType;

PyType* range_createType() {
    PyType* type = type_create("range", 1, objType);
    inheritFrom(type, objType);
    type->_new = range_new;
    type->init = range_init;
    return type;
}

Range* range_create(int argc, ...) {
    debugPrint("range_create(argc: %d)\n", argc);
    Range* range = calloc(1, sizeof(Range));
    range->base.base.typeTag = RANGE;
    range->base.base.type = rangeType;
    range->base.next = range_next;
    va_list args;
    va_start(args, argc);
    if (argc == 1) {
        range->start = 0;
        range->stop = pyObject_convertToInt(va_arg(args, PyObject*));
        range->step = 1;
    }
    if (argc == 2) {
        range->start = pyObject_convertToInt(va_arg(args, PyObject*));
        range->stop = pyObject_convertToInt(va_arg(args, PyObject*));
        range->step = 1;
    }
    if (argc == 3) {
        range->start = pyObject_convertToInt(va_arg(args, PyObject*));
        range->stop = pyObject_convertToInt(va_arg(args, PyObject*));
        range->step = pyObject_convertToInt(va_arg(args, PyObject*));
    }
    va_end(args);
    debugPrint("result: %p\n", range);
    return range;
}

PyObject* range_new(PyType* type) {
    debugPrint("range_new()\n");
    Range* range = calloc(1, sizeof(Range));
    range->base.base.typeTag = RANGE;
    range->base.base.type = rangeType;
    range->base.next = range_next;
    debugPrint("result: %p\n", range);
    return range;
}

// class range(stop, /)
// class range(start, stop, step=1, /)
PyObject* range_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("range_init(obj: %p, args: %p, kwargs: %p)", obj, args, kwargs);
    checkArgCount(args, 1, 3);
    Range* range = (Range*) obj;
    if (args->size == 1) {
        range->start = 0;
        range->stop = pyObject_convertToInt(args->head[0]);
        range->step = 1;
    }
    if (args->size == 2) {
        range->start = pyObject_convertToInt(args->head[0]);
        range->stop = pyObject_convertToInt(args->head[1]);
        range->step = 1;
    }
    if (args->size == 3) {
        range->start = pyObject_convertToInt(args->head[0]);
        range->stop = pyObject_convertToInt(args->head[1]);
        range->step = pyObject_convertToInt(args->head[2]);
    }
    return range;
}

PyObject* range_next(Iterator* iterator) {
    Range* range = (Range*) iterator->iterable;
    int value = range->start + iterator->location * range->step;
    if (range->step > 0) {
        if (value < range->stop) {
            iterator->location++;
            return int_newFrom(value);
        }
        return NULL;
    }
    if (value > range->stop) {
        iterator->location++;
        return int_newFrom(value);
    }
    return NULL;
}

Range* range_slice(Range* range, PySlice* slice) {
    debugPrint("range_slice(range: %p, slice: %p)\n", range, slice);

    int size = slice_size_i(range->start, range->stop, range->step);

    Slice normal;
    slice_normalize(&normal, size, slice);

    Range* result = range_new(rangeType);
    result->start = range->start + normal.start;
    result->stop = range->start + normal.stop;
    result->step = normal.step;

    return result;
}

int64_t range_length(Range* range) {
    int64_t start = range->start;
    int64_t stop  = range->stop;
    int64_t step  = range->step;

    if (step == 0) {
        error("range can not have 0 step value");
    }
    if (step > 0) {
        if (start >= stop) return 0;
        return (stop - start - 1) / step + 1;
    }
    if (start <= stop) return 0;
    return (start - stop - 1) / -step + 1;
}

PyObject* range_getItem(Range* range, PyObject* indexObj) {
    debugPrint("range_getItem(range: %p, indexObj: %p)\n", range, indexObj);
    int index = convertToIndex(indexObj, range_length(range), false);
    return int_newFrom(range->start + index * range->step);
}

bool range_equals(Range* range, Range* other) {
    debugPrint("range_equals(range: %p, other: %p)\n", range, other);
    int64_t len1 = range_length(range);
    int64_t len2 = range_length(other);

    if (len1 != len2) return false;
    if (len1 == 0) return true;
    if (range->start != other->start) return false;
    if (len1 == 1) return true;

    return range->step == other->step;
}

bool range_contains(Range* range, PyObject* obj) {
    debugPrint("range_contains(range: %p, obj: %p)\n", range, obj);

    if (obj->type != intType && obj->type != boolType) {
        Iterator* iter = iterator_create(range);
        PyObject* item = iterator_next(iter);
        while (item != NULL) {
            if (pyObject_eq(item, obj)) return true;
            item = iterator_next(iter);
        }
    }

    int64_t num   = pyObject_convertToInt(obj);
    int64_t start = range->start;
    int64_t stop  = range->stop;
    int64_t step  = range->step;

    // TODO: Is this even possible?
    if (step == 0) error("range.step must not be zero");

    if (step > 0) {
        if (num < start || num >= stop) return false;
    } else {
        if (num > start || num <= stop) return false;
    }

    return (num - start) % step == 0;
}

void range_print(Range* range) {
    printf("range(%d, %d", range->start, range->stop);
    if (range->step != 1) printf(", %d", range->step);
    printf(")");
}