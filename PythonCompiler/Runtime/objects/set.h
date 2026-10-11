#ifndef SET_H
#define SET_H
#include "class.h"
#include "iterable.h"

typedef struct Node {
    PyObject* data;
    struct Node* next;
} Node;

typedef struct PySet {
    Iterable base;
    Node** buckets;
    int size;
    int count;
} PySet;

PySet* set_create(int argc, ...);
Class* set_initClass();
PyObject* set_next(Iterator* iterator);
void set_add(PySet* set, PyObject* item);
void set_remove(PySet* set, PyObject* item);
bool set_contains(PySet* set, PyObject* item);
PySet* set_copy(PySet* set);
void set_print(PySet* set);

#endif //SET_H
