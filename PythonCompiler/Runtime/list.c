#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>
#include "list.h"
#include "class.h"
#include "extern.h"
#include "function.h"
#include "runtime.h"
#include "util.h"

PyList* list_create(int size, ...) {
    debugPrint("list_create(size: %d)\n", size)
    PyList* list = malloc(sizeof(PyList));
    list->base.base.type = LIST;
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

Class* list_initClass() {
    //TODO: Actual bases of list?
    Class* cls = class_create("list", 0);

    PyObject* appendName = pyObject_create_string("append");
    PyObject* appendFunc = (PyObject*) function_create_native(list_append);
    class_setAttribute(cls, appendName, appendFunc);

    return cls;
}

void list_append(PyList* list, PyObject* item) {
    debugPrint("list_append(list: %p, item: %p)\n", list, item);
    list->head = realloc(list->head, (list->size + 1) * sizeof(PyObject*));
    list->size++;
    list->head[list->size - 1] = item;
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

PyList* list_getSlice(PyList* list, PyObject* start, PyObject* end, PyObject* step) {
    debugPrint("list_getSlice(list: %p, start: %p, end: %p, step: %p)\n", list, start, end, step);

    bool isReverse = step->type == INT && step->intValue < 0;

    int startIndex = isReverse ? list->size - 1 : 0;
    if (start->type != NONE) startIndex = convertToIndex(start, list->size, true);

    int endIndex = isReverse ? -1 : list->size;
    if (end->type == INT) {
        //NOTE: Clamping larger values to index would be 1 short, those should stay list->size
        if (end->intValue < list->size) {
            endIndex = convertToIndex(end, list->size, true);
        }
    } else if (end->type != NONE) {
        printf("RUNTIME ERROR: end must be an integer!\n");
        panic();
    }

    int stepIndex = 1;
    if (step->type == INT) {
        stepIndex = step->intValue;
    } else if (step->type != NONE) {
        printf("RUNTIME ERROR: step must be an integer!\n");
        panic();
    }

    PyList* result = list_create(0);

    if (isReverse) {
        for(int i = startIndex; i > endIndex; i += stepIndex) {
            list_append(result, list->head[i]);
        }
    }
    else {
        for(int i = startIndex; i < endIndex; i += stepIndex) {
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

int list_getIndex(PyList* list, PyObject* obj)
{
    debugPrint("list_getIndex(list: %p, obj: %p)\n", list, obj);
    for(int i = 0; i < list->size; i++)
    {
        if (pyObject_cmp(EQ, list->head[i], obj)) return i;
    }
    return -1;
}

void list_print(PyList* list) {
    printf("[");
    for(int i = 0; i < list->size; i++) {
        if (i > 0) printf(", ");
        printPyObject(list->head[i], true);
    }
    printf("]");
}