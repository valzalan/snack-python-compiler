#include <stdlib.h>
#include <stdarg.h>
#include <stdio.h>
#include <string.h>
#include "dict.h"
#include "extern.h"
#include "iterator.h"
#include "runtime.h"
#include "type.h"
#include "util.h"

PyType* dictType;

PyType* dict_createType() {
    PyType* type = type_create("dict", 1, objType);
    inheritFrom(type, objType);
    type->_new = dict_new;
    type->init = dict_init;
    type->str = dict_str;

    registerMethodWithParams(type, "copy", dict_copy, sig_method_posOnly0);
    registerMethodWithParams(type, "clear", dict_clear, sig_method_posOnly0);
    Signature* getSig = signature_create(list_create(1, noneObject), 3, 0, 0, 0, 0, 0);
    registerMethodWithParams(type, "get", dict_get, getSig);
    // pop(key, /)
    // pop(key, default, /)
    registerMethodWithParams(type, "pop", dict_pop, sig_method_posOnly2);

    return type;
}

//TODO: There is a problem with hash collisions here. check later:
//NOTE: We need to keep this, or something similar.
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

// PyType* type, PyList* args, PyDict* kwargs ??????

PyObject* dict_new(PyType* type) {
    debugPrint("dict_new()\n");
    PyDict* dict = calloc(1, sizeof(PyDict));
    dict->base.base.typeTag = DICT;
    dict->base.base.type = dictType;
    dict->base.next = dict_next;
    debugPrint("result: %p\n", dict);
    return dict;
}

// class dict(**kwargs)
// class dict(mapping, /, **kwargs)
// class dict(iterable, /, **kwargs)
PyObject* dict_init(PyObject* dict, PyList* args, PyDict* kwargs) {
    debugPrint("dict_init(dict: %p, args: %p, kwargs: %p)\n", dict, args, kwargs);

    // dict(mapping) / dict(iterable)
    if (args->size > 0) {
        PyObject* arg = args->head[0];
        if (arg->type == dictType) {
            // mapping: copy its items
            PyDict* source = (PyDict*) arg;
            for (int i = 0; i < source->size; i++) {
                dict_setItem(dict, source->keys[i], source->values[i]);
            }
        } else {
            // iterable of (key, value) pairs
            Iterator* iterator = iterator_create((Iterable*) arg);
            PyObject* item = iterator_next(iterator);
            while (item != NULL) {
                Iterator* subIterator = iterator_create((Iterable*) item);
                PyObject* key = iterator_next(subIterator);
                PyObject* value = iterator_next(subIterator);
                dict_setItem(dict, key, value);
                item = iterator_next(iterator);
            }
        }
    }

    // dict(**kwargs)
    for (int i = 0; i < kwargs->size; i++) {
        dict_setItem(dict, kwargs->keys[i], kwargs->values[i]);
    }

    return dict;
}

//TODO: Rename!! Where is this even used??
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

bool dict_containsKeyStr(PyDict* dict, char* key) {
    debugPrint("dict_containsKey(dict: %p, key: %p)\n", dict, key);
    return dict_getKeyIndex(dict, str_create(key)) != -1;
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

PyObject* dict_clear(PyDict* dict) {
    debugPrint("dict_clear(dict: %p)\n", dict);
    dict->size = 0;
    return noneObject;
}

PyObject* dict_get(PyDict* dict, PyObject* key, PyObject* defaultValue) {
    debugPrint("dict_get(dict: %p, key: %p, defaultValue: %p)\n", dict, key, defaultValue);
    int index = dict_getKeyIndex(dict, key);
    return index != -1 ? dict->values[index] : defaultValue;
}

// pop(key, /)
// pop(key, default, /)
//TODO: Make the one pos arg variant work as well!! We need to add min and max pos arg count to Signature
PyObject* dict_pop(PyDict* dict, PyObject* key, PyObject* defaultValue) {
    debugPrint("dict_pop(dict: %p, key: %p, defaultValue: %p)\n", dict, key, defaultValue);
    int index = dict_getKeyIndex(dict, key);
    if (index == -1) {
        //TODO: This is never true currently
        if (defaultValue == 0) error("KeyError: key not found");
        return defaultValue;
    }

    PyObject* value = dict->values[index];
    int remaining = dict->size - index - 1;

    if (remaining > 0) {
        memmove(dict->keys + index, dict->keys + index + 1, (size_t) remaining * sizeof(PyObject*));
        memmove(dict->values + index, dict->values + index + 1, (size_t) remaining * sizeof(PyObject*));
    }

    dict->size--;
    return value;
}

bool dict_equals(PyDict* dict, PyDict* other) {
    debugPrint("dict_pop(dict: %p, other: %p)\n", dict, other);
    if (dict == other) return true;
    if (dict->size != other->size) return false;
    for (int i = 0; i < dict->size; i++) {
        int otherIndex = dict_getKeyIndex(other, dict->keys[i]);
        if (otherIndex == -1) return false;
        if (!pyObject_eq(dict->values[i], other->values[otherIndex])) return false;
    }
    return true;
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

PyString* dict_str(PyObject* obj) {
    PyDict* dict = (PyDict*) obj;
    PyString* str = str_create("{");
    for (int i = 0; i < dict->size; i++) {
        if (i != 0) {
            str_appendStr(str, ", ");
        }
        PyObject* key = dict->keys[i];
        //TODO: This will need to be a __repr__ instead of __str__?
        str_concat(str, key->type->str(key));
        str_appendStr(str, ": ");
        PyObject* value = dict->values[i];
        //TODO: This will need to be a __repr__ instead of __str__?
        str_appendStr(str, value->type->str(value));
    }
    str_appendStr(str, "}");
    return str;
}
