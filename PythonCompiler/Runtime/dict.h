#ifndef DICT_H
#define DICT_H
#include "iterable.h"

typedef struct PyDict {
    Iterable base;
    int size;
    uint64_t* keys;
    PyObject** values;
} PyDict;

PyDict* dict_create(int size, ...);
PyObject* dict_getItem(PyDict* dict, PyObject* key);
void dict_setItem(PyDict* dict, PyObject* key, PyObject* value);

#endif //DICT_H