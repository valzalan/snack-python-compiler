#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>
#include "list.h"
#include "extern.h"
#include "runtime.h"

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

void list_append(PyList* list, PyObject* item) {
    debugPrint("list_append(list: %p, item: %p)\n", list, item);
    list->head = realloc(list->head, (list->size + 1) * sizeof(PyObject*));
    list->size++;
    list->head[list->size - 1] = item;
}

int convertToIndex(PyObject* obj, int size) {
    debugPrint("convertToIndex(obj: %p, size: %d)\n", obj, size)
    if (obj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }
    int index = obj->intValue;
    if (index < 0) {
        index = size + index;
    }
    if (index < 0 || index >= size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    debugPrint("result: %d\n", index);
    return index;
}

void list_setItem(PyList* list, PyObject* indexObj, PyObject* item) {
    int index = convertToIndex(indexObj, list->size);
    list->head[index] = item;
}

PyObject* list_getItem(PyList* list, PyObject* indexObj) {
    debugPrint("list_getItem(list: %p, indexObj: %p)\n", list, indexObj);
    int index = convertToIndex(indexObj, list->size);
    return list->head[index];
}

PyObject* list_next(Iterator* iterator) {
    debugPrint("list_next(iterator: %p)\n", iterator);
    PyList* list = (PyList*) iterator->iterable;
    if (iterator->location < list->size) {
        return list->head[iterator->location++];
    }
    return NULL;
}

void list_print(PyList* list) {
    printf("list: [");
    for(int i = 0; i < list->size; i++) {
        if (i > 0) printf(", ");
        printPyObject(list->head[i], true);
    }
    printf("]");
}