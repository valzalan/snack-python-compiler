#include <stdio.h>
#include <stdlib.h>
#include <stdarg.h>
#include <string.h>
#include "runtime.h"
#include "tuple.h"
#include "int.h"
#include "iterator.h"
#include "slice.h"
#include "util.h"

PyType* tupleType;

void tuple_initType() {
    type_initFor(tupleType, "tuple", 1, objType);
    tupleType->_new = tuple_new;
    tupleType->init = tuple_init;
    tupleType->add = tuple_concat;
    tupleType->mult = tuple_multiply;
    tupleType->str = tuple_str;

    registerMethodWithParams(tupleType, "count", tuple_count, sig_method_posOnly1);
    Signature* indexSig = signature_create(list_create(2, int_newFrom(0), int_newFrom(INT64_MAX)), 4, 0, 0, 0, 0, 0);
    registerMethodWithParams(tupleType, "index", tuple_index, indexSig);
}

//TODO: Can we just reuse the PyList functions here? PyTuple IS just a regular PyList! Think about it sometime.

PyTuple* tuple_create(int size, ...) {
    PyTuple* tuple = calloc(1, sizeof(PyTuple));
    tuple->base.base.typeTag = TUPLE;
    tuple->base.base.type = tupleType;
    tuple->size = size;
    tuple->base.next = tuple_next;
    tuple->head = malloc(sizeof(PyObject*) * size);
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        tuple->head[i] = va_arg(args, PyObject*);
    }
    va_end(args);
    return tuple;
}

PyObject* tuple_new(PyType* type) {
    debugPrint("tuple_new()\n");
    PyTuple* tuple = calloc(1, sizeof(PyTuple));
    tuple->base.base.typeTag = TUPLE;
    tuple->base.base.type = tupleType;
    tuple->base.next = tuple_next;
    debugPrint("result: %p\n", tuple);
    return tuple;
}

// class tuple(iterable=(), /)
PyObject* tuple_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("tuple_init(obj: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    checkArgCount(args, 0, 1);
    checkKeywordArgs(kwargs, list_fromStrings(0));
    //TODO: Type check arg if its iterable
    PyTuple* tuple = (PyTuple*) obj;
    if (args->size == 0) return tuple;
    PyObject* iterable = args->head[0];
    Iterator* iterator = iterator_create((Iterable*) iterable);
    PyObject* item = iterator_next(iterator);
    while (item != NULL) {
        tuple_append(tuple, item);
        item = iterator_next(iterator);
    }
    return tuple;
}

PyTuple* tuple_createFromArray(int size, PyObject** items) {
    PyTuple* tuple = calloc(1, sizeof(PyTuple));
    tuple->base.base.typeTag = TUPLE;
    tuple->base.base.type = tupleType;
    tuple->size = size;
    tuple->base.next = tuple_next;
    tuple->head = malloc(sizeof(PyObject*) * size);
    for (int i = 0; i < size; i++) {
        tuple->head[i] = items[i];
    }
    return tuple;
}

void tuple_append(PyTuple* tuple, PyObject* item) {
    tuple->head = realloc(tuple->head, (tuple->size + 1) * sizeof(PyObject*));
    tuple->size++;
    tuple->head[tuple->size - 1] = item;
}

PyObject* tuple_getItem(PyTuple* tuple, PyObject* indexObj) {
    debugPrint("tuple_getItem(tuple: %p, indexObj: %p)\n", tuple, indexObj);
    int index = convertToIndex(indexObj, tuple->size, false);
    return tuple->head[index];
}

PyObject* tuple_next(Iterator* iterator) {
    PyTuple* tuple = (PyTuple*) iterator->iterable;
    if (iterator->location < tuple->size) {
        return tuple->head[iterator->location++];
    }
    return NULL;
}

PyTuple* tuple_slice(PyTuple* tuple, PySlice* slice) {
    debugPrint("tuple_slice(tuple: %p, slice: %p)\n", tuple, slice);

    Slice normal;
    slice_normalize(&normal, tuple->size, slice);

    PyTuple* result = tuple_create(0);

    if (normal.step < 0) {
        for(int i = normal.start; i > normal.stop; i += normal.step) {
            tuple_append(result, tuple->head[i]);
        }
    }
    else {
        for(int i = normal.start; i < normal.stop; i += normal.step) {
            tuple_append(result, tuple->head[i]);
        }
    }

    return result;
}

bool tuple_contains(PyTuple* tuple, PyObject* obj) {
    debugPrint("tuple_contains(tuple: %p, obj: %p)\n", tuple, obj);
    for (int i = 0; i < tuple->size; i++) {
        if (pyObject_cmp(EQ, tuple->head[i], obj)) return true;
    }
    return false;
}

PyObject* tuple_concat(PyObject* a, PyObject* b) {
    debugPrint("tuple_concat(a: %p, b: %p)\n", a, b);
    PyTuple* tupleA = (PyTuple*) a;
    PyTuple* tupleB = (PyTuple*) b;
    PyTuple* result = tuple_create(0);
    //TODO: This could be done more efficiently?
    for (int i = 0; i < tupleA->size; i++) tuple_append(result, tupleA->head[i]);
    for (int i = 0; i < tupleB->size; i++) tuple_append(result, tupleB->head[i]);
    return result;
}

PyObject* tuple_multiply(PyObject* a, PyObject* b) {
    debugPrint("tuple_multiply(a: %p, b: %p)\n", a, b);
    PyTuple* tuple = a->type == tupleType ? a : b;
    int64_t n = pyObject_convertToInt(a->type == tupleType ? b : a);

    if (n < 0) n = 0;
    int64_t size = tuple->size * n;

    PyTuple* result = tuple_create(0);
    result->head = realloc(result->head, sizeof(PyObject*) * size);
    result->size = size;
    for (int i = 0; i < n; i++) {
        memcpy(result->head + i * tuple->size, tuple->head, sizeof(PyObject*) * tuple->size);
    }

    debugPrint("result: %p\n", result);
    return result;
}

PyObject* tuple_count(PyTuple* tuple, PyObject* value) {
    debugPrint("tuple_count(tuple: %p, value: %p)\n", tuple, value);
    int count = 0;
    for(int i = 0; i < tuple->size; i++) {
        //TODO: This is not fully correct, because comparisons are lacking certain edge-cases?
        if(pyObject_cmp(EQ, tuple->head[i], value)) count++;
    }
    return int_newFrom(count);
}

// index(value[, start[, stop]])
// TODO: The clamping is wrong here, fix later
PyObject* tuple_index(PyTuple* tuple, PyObject* value, PyObject* start, PyObject* stop) {
    debugPrint("tuple_index(list: %p, value: %p, start: %p, stop: %p)\n", tuple, value, start, stop);
    int startIndex = 0;
    if (start != NULL && start != noneObject) startIndex = convertToIndex(start, tuple->size, true);
    int stopIndex = tuple->size;
    if (stop != NULL && stop != noneObject) stopIndex = convertToIndex(stop, tuple->size + 1, true);

    for (int i = startIndex; i < stopIndex; i++) {
        if (pyObject_cmp(EQ, tuple->head[i], value)) return int_newFrom(i);
    }

    error("tuple.index(): value was not found in list");
}

bool tuple_equals(PyTuple* tuple, PyTuple* other) {
    debugPrint("tuple_equals(tuple: %p, other: %p)\n", tuple, other);
    if (tuple == other) return true;
    if (tuple->size != other->size) return false;
    for (int i = 0; i < tuple->size; i++) {
        if (!pyObject_eq(tuple->head[i], other->head[i])) return false;
    }
    return true;
}

void tuple_print(PyTuple* tuple) {
    printf("(");
    for (int i = 0; i < tuple->size; i++) {
        if (i > 0) printf(", ");
        printPyObject(tuple->head[i], true);
    }
    //NOTE: Tuples with one element are always printed with a trailing comma. eg.: (5,)
    if (tuple->size == 1) printf(",");
    printf(")");
}

PyString* tuple_str(PyObject* obj) {
    PyTuple* tuple = (PyTuple*) obj;
    PyString* str = str_create("(");
    for (int i = 0; i < tuple->size; i++) {
        if (i > 0) str_appendStr(str, ", ");
        PyObject* item = tuple->head[i];
        //TODO: __repr__ instead?
        str = str_concat(str, item->type->str(item));
    }
    //NOTE: Tuples with one element are always printed with a trailing comma. eg.: (5,)
    if (tuple->size == 1) str_appendStr(str, ",");
    str_appendStr(str, ")");
    return str;
}
