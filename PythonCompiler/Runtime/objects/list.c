#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "list.h"
#include "PyTypeEnum.h"
#include "function.h"
#include "iterator.h"
#include "int.h"
#include "runtime.h"
#include "slice.h"
#include "string.h"
#include "util.h"

PyType* listType;

void list_initType() {
    type_initFor(listType, "list", 1, objType);
    listType->_new = list_new;
    listType->init = list_init;
    listType->add = list_concat;
    listType->mult = list_multiply;
    listType->str = list_str;

    registerMethodWithParams(listType, "append", list_append, sig_method_posOnly1);
    registerMethodWithParams(listType, "extend", list_extend, sig_method_posOnly1);
    Signature* popSig = signature_create(list_create(1, int_newFrom(-1)), 2, 0, 0, 0, 0, 0);
    registerMethodWithParams(listType, "pop", list_pop, popSig);
    registerMethodWithParams(listType, "remove", list_remove, sig_method_posOnly1);
    registerMethodWithParams(listType, "insert", list_insert, sig_method_posOnly2);
    registerMethodWithParams(listType, "copy", list_copy, sig_method_posOnly0);
    registerMethodWithParams(listType, "clear", list_clear, sig_method_posOnly0);
    registerMethodWithParams(listType, "count", list_count, sig_method_posOnly1);
    Signature* indexSig = signature_create(list_create(2, int_newFrom(0), int_newFrom(INT64_MAX)), 4, 0, 0, 0, 0, 0);
    registerMethodWithParams(listType, "index", list_index, indexSig);
    registerMethodWithParams(listType, "reverse", list_reverse, sig_method_posOnly0);
}

PyList* list_create(int size, ...) {
    debugPrint("list_create(size: %d)\n", size)
    PyList* list = calloc(1, sizeof(PyList));
    list->base.base.typeTag = LIST;
    list->base.base.type = listType;
    list->size = size;
    list->base.next = list_next;
    list->head = malloc(sizeof(PyObject*) * size);
    va_list args;
    va_start(args, size);
    for (int i = 0; i < size; i++) {
        list->head[i] = va_arg(args, PyObject*);
        debugPrint("va_arg: %p\n", list->head[i]);
    }
    va_end(args);
    debugPrint("result: %p\n", list);
    return list;
}

PyList* list_fromStrings(int size, ...) {
    PyList* list = list_create(0);
    va_list args;
    va_start(args, size);
    for(int i = 0; i < size; i++) {
        list_append(list, (PyObject*) str_create(va_arg(args, char*)));
    }
    va_end(args);
    return list;
}

PyList* list_fromInts(int size, ...) {
    PyList* list = list_create(0);
    va_list args;
    va_start(args, size);
    for(int i = 0; i < size; i++) {
        list_append(list, int_newFrom(va_arg(args, int)));
    }
    va_end(args);
    return list;
}

PyObject* list_new(PyType* type) {
    debugPrint("list_new()\n");
    PyList* list = calloc(1, sizeof(PyList));
    list->base.base.typeTag = LIST;
    list->base.base.type = listType;
    list->base.next = list_next;
    debugPrint("result: %p\n", list);
    return list;
}

// list(iterable=(), /)
PyObject* list_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("list_init(list: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    checkArgCount(args, 0, 1);
    checkKeywordArgs(kwargs, list_fromStrings(0));
    //TODO: Type check arg?
    PyList* list = (PyList*) obj;
    if (args->size == 0) return list;
    PyObject* iterable = args->head[0];
    Iterator* iterator = iterator_create((Iterable*) iterable);
    PyObject* item = iterator_next(iterator);
    while (item != NULL) {
        list_append(list, item);
        item = iterator_next(iterator);
    }
    return list;
}

PyObject* list_append(PyList* list, PyObject* item) {
    debugPrint("list_append(list: %p, item: %p)\n", list, item);
    list->head = realloc(list->head, (list->size + 1) * sizeof(PyObject*));
    list->size++;
    list->head[list->size - 1] = item;
    //TODO: We could maybe add IsVoid to Signature instead, and return noneObject while in callPyObject or something?
    return noneObject;
}

void list_prepend(PyList* list, PyObject* item) {
    debugPrint("list_prepend(list: %p, item: %p)\n", list, item);
    list->head = realloc(list->head, (list->size + 1) * sizeof(PyObject*));
    list->size++;
    for (int i = list->size - 1; i > 0; i--) {
        list->head[i] = list->head[i - 1];
    }
    list->head[0] = item;
}

void list_setItem(PyList* list, PyObject* indexObj, PyObject* item) {
    int index = convertToIndex(indexObj, list->size, false);
    list->head[index] = item;
}

PyObject* list_getItem(PyList* list, PyObject* indexObj) {
    debugPrint("list_getItem(list: %p, indexObj: %p)\n", list, indexObj);
    int index = convertToIndex(indexObj, list->size, false);
    return list->head[index];
}

PyList* list_slice(PyList* list, PySlice* slice) {
    debugPrint("list_slice(list: %p, slice: %p)\n", list, slice);

    Slice normal;
    slice_normalize(&normal, list->size, slice);

    PyList* result = list_create(0);

    if (normal.step < 0) {
        for(int i = normal.start; i > normal.stop; i += normal.step) {
            list_append(result, list->head[i]);
        }
    } else {
        for(int i = normal.start; i < normal.stop; i += normal.step) {
            list_append(result, list->head[i]);
        }
    }
    return result;
}


bool list_contains(PyList* list, PyObject* obj) {
    debugPrint("list_contains(list: %p, obj: %p)\n", list, obj);
    for (int i = 0; i < list->size; i++) {
        if (pyObject_cmp(EQ, list->head[i], obj)) return true;
    }
    return false;
}

PyObject* list_next(Iterator* iterator) {
    debugPrint("list_next(iterator: %p)\n", iterator);
    PyList* list = (PyList*) iterator->iterable;
    if (iterator->location < list->size) {
        return list->head[iterator->location++];
    }
    return NULL;
}

int list_getIndex(PyList* list, PyObject* obj) {
    debugPrint("list_getIndex(list: %p, obj: %p)\n", list, obj);
    for(int i = 0; i < list->size; i++) {
        if (pyObject_cmp(EQ, list->head[i], obj)) return i;
    }
    return -1;
}

PyObject* list_concat(PyObject* a, PyObject* b) {
    debugPrint("list_concat(a: %p, b: %p)\n", a, b);
    PyList* listA = (PyList*) a;
    PyList* listB = (PyList*) b;
    PyList* result = list_create(0);
    //TODO: This could be done more efficiently
    for (int i = 0; i < listA->size; i++) list_append(result, listA->head[i]);
    for (int i = 0; i < listB->size; i++) list_append(result, listB->head[i]);
    return result;
}

PyObject* list_multiply(PyObject* a, PyObject* b) {
    debugPrint("list_multiply(a: %p, b: %p)\n", a, b);
    PyList* list = a->type == listType ? a : b;
    int64_t n = pyObject_convertToInt(a->type == listType ? b : a);

    if(n < 0) n = 0;
    int64_t size = list->size * n;

    PyList* result = list_create(0);
    result->head = realloc(result->head, sizeof(PyObject*) * size);
    result->size = size;
    for(int i = 0; i < n; i++) {
        memcpy(result->head + i * list->size, list->head, sizeof(PyObject*) * list->size);
    }

    debugPrint("result: %p\n", result);
    return result;
}

//TODO: We could optimize it with a simple memory copy maybe? Both lengths are known, and lists are dyn arrays
//TODO: a.extend(a) problem!
PyObject* list_extend(PyList* list, PyObject* iterable) {
    debugPrint("list_extend(list: %p, iterable: %p)\n", list, iterable);
    Iterator* iter = iterator_create((Iterable*) iterable);
    PyObject* item = iterator_next(iter);
    while(item != NULL) {
        list_append(list, item);
        item = iterator_next(iter);
    }
    return noneObject;
}

// pop(index=-1, /)
PyObject* list_pop(PyList* list, PyObject* indexObj) {
    debugPrint("list_pop(list: %p, index: %p)\n", list, indexObj);
    int index = convertToIndex(indexObj, list->size, false);
    PyObject* item = list->head[index];

    int remaining = list->size - index - 1;
    if (remaining > 0) {
        memmove(list->head + index, list->head + index + 1, (size_t) remaining * sizeof(PyObject*));
    }

    list->size--;
    return item;
}

PyObject* list_remove(PyList* list, PyObject* value) {
    debugPrint("list_remove(list: %p, value: %p)\n", list, value);
    int index = list_getIndex(list, value);
    if (index == -1) {
        error("list.remove(): argument not in list");
    }
    list_pop(list, int_newFrom(index));
    return noneObject;
}

// insert(index, value, /)
PyObject* list_insert(PyList* list, PyObject* indexObj, PyObject* value) {
    debugPrint("list_insert(list: %p, indexObj: %p, value: %p)\n", list, indexObj, value);
    //TODO: This is not completely correct? We need to clamp the end inclusively here?
    int index = convertToIndex(indexObj, list->size, true);
    list->head = realloc(list->head, (list->size + 1) * sizeof(PyObject*));
    list->size++;
    memmove(list->head + index + 1, list->head + index, (size_t) (list->size - 1 - index) * sizeof(PyObject*));
    list->head[index] = value;
    return noneObject;
}

PyList* list_copy(PyList* list) {
    debugPrint("list_copy(list: %p)\n", list);
    PyList* result = list_new(listType);
    result->size = list->size;
    result->head = malloc(sizeof(PyObject*) * list->size);
    memcpy(result->head, list->head, sizeof(PyObject*) * list->size);
    return result;
}

PyObject* list_clear(PyList* list) {
    debugPrint("list_clear(list: %p)\n", list);
    list->size = 0;
    return noneObject;
}

// count(value, /)
PyObject* list_count(PyList* list, PyObject* value) {
    debugPrint("list_count(list: %p, value: %p)\n", list, value);
    int count = 0;
    for(int i = 0; i < list->size; i++) {
        //TODO: This is not fully correct, because comparisons are lacking certain edge-cases?
        if(pyObject_cmp(EQ, list->head[i], value)) count++;
    }
    return int_newFrom(count);
}

// index(value[, start[, stop]])
// TODO: The clamping is wrong here, fix later
PyObject* list_index(PyList* list, PyObject* value, PyObject* start, PyObject* stop) {
    debugPrint("list_index(list: %p, value: %p, start: %p, stop: %p)\n", list, value, start, stop);
    int startIndex = 0;
    if (start != NULL && start != noneObject) startIndex = convertToIndex(start, list->size, true);
    int stopIndex = list->size;
    if (stop != NULL && stop != noneObject) stopIndex = convertToIndex(stop, list->size + 1, true);

    for (int i = startIndex; i < stopIndex; i++) {
        if (pyObject_cmp(EQ, list->head[i], value)) return int_newFrom(i);
    }

    error("list.index(): value was not found in list");
}

PyObject* list_reverse(PyList* list) {
    debugPrint("list_reverse(list: %p)\n", list);
    for (int i = 0, j = list->size - 1; i < j; i++, j--) {
        PyObject* tmp = list->head[i];
        list->head[i] = list->head[j];
        list->head[j] = tmp;
    }
    return noneObject;
}

// TODO: Handle distinct cyclic lists (a nd b each containing themselves). Currently this recurses forever, have to add a depth guard?
bool list_equals(PyList* list, PyList* other) {
    debugPrint("list_equals(list: %p, other: %p)\n", list, other);
    if (list == other) return true;
    if (list->size != other->size) return false;
    for (int i = 0; i < list->size; i++) {
        if(!pyObject_eq(list->head[i], other->head[i])) return false;
    }
    return true;
}

void list_print(PyList* list) {
    printf("[");
    for(int i = 0; i < list->size; i++) {
        if (i > 0) printf(", ");
        printPyObject(list->head[i], true);
    }
    printf("]");
}

PyString* list_str(PyObject* obj) {
    PyList* list = (PyList*)obj;
    PyString* str = str_create("[");
    for(int i = 0; i < list->size; i++) {
        if (i > 0) str_appendStr(str, ", ");
        PyObject* item = list->head[i];
        str = str_concat(str, item->type->str(item));
    }
    str_appendStr(str, "]");
    return str;
}