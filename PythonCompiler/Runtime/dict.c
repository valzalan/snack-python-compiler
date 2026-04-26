#include <stdlib.h>
#include <stdarg.h>
#include "dict.h"

#include <stdio.h>

#include "extern.h"
#include "runtime.h"

PyDict* dict_create(int argc, ...) {
    debugPrint("dict_create(argc: %d)\n", argc);

    int size = argc / 2;

    PyDict* dict = malloc(sizeof(PyDict));
    dict->base.base.type = DICT;
    dict->size = size;
    //TODO:
    // dict->base.next = list_next;
    dict->keys = malloc(sizeof(uint64_t) * size);
    dict->values = malloc(sizeof(PyObject*) * size);

    va_list args;
    va_start(args, argc);
    for (int i = 0; i < size; i++) {
        PyObject* key = va_arg(args, PyObject*);
        debugPrint("key: %p\n", key);
        dict->keys[i] = pyObject_hash(key);
        debugPrint("hashed key: %llu\n", dict->keys[i]);
        dict->values[i] = va_arg(args, PyObject*);
        debugPrint("value: %p\n", dict->values[i]);
    }
    va_end(args);

    debugPrint("result: %p\n", dict);
    return dict;
}

int getKeyIndex(PyDict* dict, PyObject* key) {
    debugPrint("getKeyIndex(dict: %p, key: %p)\n", dict, key);
    for (int i = 0; i < dict->size; i++) {
        if (dict->keys[i] == pyObject_hash(key)) {
            return i;
        }
    }

    printf("RUNTIME ERROR: Dictionary doesn't contain key: ");
    printPyObject(key);
    printf("\n");
    panic();
}

PyObject* dict_getItem(PyDict* dict, PyObject* key) {
    debugPrint("dict_getItem(dict: %p, key: %p)\n", dict, key);
    int index = getKeyIndex(dict, key);
    return dict->values[index];
}

void dict_setItem(PyDict* dict, PyObject* key, PyObject* value) {
    debugPrint("dict_setItem(dict: %p, key: %p, value: %p)\n", dict, key, value);
    int index = getKeyIndex(dict, key);
    dict->values[index] = value;
}
