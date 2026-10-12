#include <stdlib.h>
#include <stdarg.h>
#include <stdio.h>
#include <string.h>
#include "dict.h"
#include "extern.h"
#include "iterator.h"
#include "runtime.h"

//TODO: There is a problem with hash collisions here. check later:

PyDict* dict_create(int argc, ...) {
    debugPrint("dict_create(argc: %d)\n", argc);
    PyDict* dict = calloc(1, sizeof(PyDict));
    dict->base.base.typeTag = DICT;
    dict->base.base.type = dictType;
    dict->base.next = dict_next;
    // dict->key_hashes = malloc(sizeof(uint64_t) * size);

    va_list args;
    va_start(args, argc);
    //NOTE: Initial arguments can contain duplicate keys.
    for (int i = 0; i < argc / 2; i++) {
        dict_setItem(dict, va_arg(args, PyObject*), va_arg(args, PyObject*));
    }
    va_end(args);

    debugPrint("result: %p\n", dict);
    return dict;
}

PyObject* dict_getValue(Iterator* iterator) {
    debugPrint("dict_getValue(iterator: %p)\n", iterator);
    PyDict* dict = (PyDict*) iterator->iterable;
    if (iterator->location < dict->size) {
        return dict->values[iterator->location];
    }
    return NULL;
}

PyObject* dict_next(Iterator* iterator) {
    debugPrint("dict_next(iterator: %p)\n", iterator);
    PyDict* dict = (PyDict*) iterator->iterable;
    if (iterator->location < dict->size) {
        return dict->keys[iterator->location++];
    }
    return NULL;
}

int dict_getKeyIndex(PyDict* dict, PyObject* key) {
    debugPrint("getKeyIndex(dict: %p, key: %p)\n", dict, key);
    for (int i = 0; i < dict->size; i++) {
        if (pyObject_hash(dict->keys[i]) == pyObject_hash(key) && pyObject_cmp(EQ, dict->keys[i], key)) {
            return i;
        }
    }
    return -1;
}

PyObject* dict_getItem(PyDict* dict, PyObject* key, bool throwError) {
    debugPrint("dict_getItem(dict: %p, key: %p)\n", dict, key);
    int index = dict_getKeyIndex(dict, key);
    if (index != -1) {
        return dict->values[index];
    }
    if (throwError) {
        printf("RUNTIME ERROR: Dictionary doesn't contain key: ");
        printPyObject(key, false);
        printf("\n");
        panic();
    }
    return NULL;
}

void dict_setItem(PyDict* dict, PyObject* key, PyObject* value) {
    debugPrint("dict_setItem(dict: %p, key: %p, value: %p)\n", dict, key, value);
    int index = dict_getKeyIndex(dict, key);
    if (index != -1) {
        dict->values[index] = value;
    } else {
        index = dict->size;
        dict->size++;
        dict->keys = realloc(dict->keys, dict->size * sizeof(PyObject*));
        dict->keys[index] = key;
        dict->values = realloc(dict->values, dict->size * sizeof(PyObject*));
        dict->values[index] = value;
    }
}

bool dict_containsKey(PyDict* dict, PyObject* key) {
    debugPrint("dict_containsKey(dict: %p, key: %p)\n", dict, key);
    return dict_getKeyIndex(dict, key) != -1;
}

PyDict* dict_copy(PyDict* dict) {
    debugPrint("dict_copy(dict: %p)\n", dict);
    PyDict* result = dict_create(0);
    result->size = dict->size;
    if (dict->size == 0) return result;
    result->keys = malloc(sizeof(PyObject*) * dict->size);
    result->values = malloc(sizeof(PyObject*) * dict->size);
    memcpy(result->keys, dict->keys, sizeof(PyObject*) * dict->size);
    memcpy(result->values, dict->values, sizeof(PyObject*) * dict->size);
    return result;
}

//TODO: Maybe these would be faster if we built the string into a buffer and then just call printf once. But then we need a dynamic buffer with realloc. Ehh
//NOTE: eg.: {1: 1, 2: 2, 3: 3}
void dict_print(PyDict* dict) {
    printf("{");
    for(int i = 0; i < dict->size; i++) {
        if (i != 0) {
            printf(", ");
        }
        printPyObject(dict->keys[i], true);
        printf(": ");
        printPyObject(dict->values[i], true);
    }
    printf("}");
}
