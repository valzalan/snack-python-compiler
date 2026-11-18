#ifndef SET_H
#define SET_H
#include "iterable.h"
#include "type.h"

extern PyType* setType;

typedef struct Node {
    PyObject* data;
    struct Node* next;
} Node;

typedef struct PySet {
    Iterable base;
    Node** buckets;
    //TODO: Maybe rename to capacity?
    int size;
    int count;
} PySet;

PySet* set_create(int argc, ...);
PyType* set_createType();
PyObject* set_new(PyType* type);
PyObject* set_init(PyObject* list, PyList* args, PyDict* kwargs);
PyObject* set_next(Iterator* iterator);
void set_add(PySet* set, PyObject* item);
void set_remove(PySet* set, PyObject* item);
void set_discard(PySet* set, PyObject* item);
bool set_contains(PySet* set, PyObject* item);
PySet* set_copy(PySet* set);
void set_clear(PySet* set);
PyObject* set_pop(PySet* set);
void set_print(PySet* set);

#endif //SET_H
