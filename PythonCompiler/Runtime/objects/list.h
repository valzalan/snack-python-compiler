#ifndef LIST_H
#define LIST_H

#include "iterable.h"
#include "object.h"
#include "slice.h"
#include "dict.h"

extern PyType* listType;

typedef struct PyType PyType;
typedef struct PyDict PyDict;
typedef struct PySlice PySlice;

typedef struct PyList {
    Iterable base;
    int size;
    PyObject** head;
} PyList;

PyList* list_create(int size, ...);
PyList* list_fromStrings(int size, ...);
PyList* list_fromInts(int size, ...);
PyType* list_createType();
PyObject* list_new(PyType* type);
PyObject* list_init(PyObject* list, PyList* args, PyDict* kwargs);
PyObject* list_append(PyList* list, PyObject* obj);
void list_prepend(PyList* list, PyObject* item);
PyObject* list_getItem(PyList* list, PyObject* index);
void list_setItem(PyList* list, PyObject* index, PyObject* item);
PyList* list_slice(PyList* list, PySlice* slice);
bool list_contains(PyList* list, PyObject* obj);
PyObject* list_next(Iterator* iterator);
int list_getIndex(PyList* list, PyObject* obj);
PyObject* list_concat(PyObject* a, PyObject* b);
PyObject* list_multiply(PyObject* a, PyObject* b);
PyObject* list_extend(PyList* list, PyObject* iterable);
PyObject* list_pop(PyList* list, PyObject* indexObj);
PyObject* list_remove(PyList* list, PyObject* value);
PyObject* list_insert(PyList* list, PyObject* index, PyObject* value);
PyList* list_copy(PyList* list);
PyObject* list_clear(PyList* list);
PyObject* list_count(PyList* list, PyObject* value);
PyObject* list_index(PyList* list, PyObject* value, PyObject* start, PyObject* stop);
PyObject* list_reverse(PyList* list);
bool list_equals(PyList* list, PyList* other);
void list_print(PyList* list);
PyString* list_str(PyObject* obj);

#endif //LIST_H
