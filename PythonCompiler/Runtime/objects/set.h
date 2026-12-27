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

void set_initType();
PySet* set_create(int argc, ...);
PyObject* set_new(PyType* type);
PyObject* set_init(PyObject* list, PyList* args, PyDict* kwargs);
PyObject* set_next(Iterator* iterator);
PyObject* set_add(PySet* set, PyObject* item);
PyObject* set_remove(PySet* set, PyObject* item);
PyObject* set_discard(PySet* set, PyObject* item);
bool set_contains(PySet* set, PyObject* item);
PySet* set_copy(PySet* set);
PyObject* set_clear(PySet* set);
PyObject* set_pop(PySet* set);
PyObject* set_update(PySet* set, PyTuple* others);
bool set_equals(PySet* set, PySet* other);
void set_print(PySet* set);
PyString* set_repr(PyObject* obj);

#endif //SET_H
