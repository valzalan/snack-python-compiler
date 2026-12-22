#ifndef DICT_H
#define DICT_H
#include "iterable.h"

extern PyType* dictType;

typedef struct PyList PyList;

typedef struct PyDict {
    Iterable base;
    int size;
    //TODO: Storing the hash itself as well may be a better solution,
    // otherwise there is an extra deref and hash func call on every access and check?
    // uint64_t* key_hashes;
    // Can we just store the hash directly without storing a PyObject?
    PyObject** keys;
    PyObject** values;
} PyDict;

PyDict* dict_create(int argc, ...);
PyType* dict_createType();
PyObject* dict_new(PyType* type);
PyObject* dict_init(PyObject* dict, PyList* args, PyDict* kwargs);
PyObject* dict_getValue(Iterator* iterator);
PyObject* dict_next(Iterator* iterator);
PyObject* dict_getItem(PyDict* dict, PyObject* key, bool throwError);
int dict_getKeyIndex(PyDict* dict, PyObject* key);
void dict_setItem(PyDict* dict, PyObject* key, PyObject* value);
bool dict_containsKey(PyDict* dict, PyObject* key);
bool dict_containsKeyStr(PyDict* dict, char* key);
PyDict* dict_copy(PyDict* dict);
PyObject* dict_clear(PyDict* dict);
PyObject* dict_get(PyDict* dict, PyObject* key, PyObject* defaultValue);
PyObject* dict_pop(PyDict* dict, PyObject* key, PyObject* defaultValue);
bool dict_equals(PyDict* dict, PyDict* other);
void dict_print(PyDict* dict);
PyString* dict_str(PyObject* obj);

#endif //DICT_H