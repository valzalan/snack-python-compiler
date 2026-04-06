#ifndef PY_LIST_H
#define PY_LIST_H
#include "iterator.h"
#include "pyObj.h"

extern void panic();

typedef struct PyList
{
    PyObj base;
    int size;
    PyObj** head;
} PyList;

PyList* pyList_create(int size, ...);
void pyList_append(PyList* list, PyObj* obj);
PyObj* pyList_getItem(PyList* list, PyObj* index);
void pyList_setItem(PyList* list, PyObj* index, PyObj* item);
PyObj* list_next(Iterator* iterator, PyList* list);

#endif //PY_LIST_H
