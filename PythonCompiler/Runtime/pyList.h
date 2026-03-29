#ifndef PY_LIST_H
#define PY_LIST_H
#include "pyObj.h"

extern void panic();

typedef struct PyList
{
    int size;
    PyObj** head;
} PyList;

PyList* createPyList(int size, ...);
void pyList_append(PyList* list, PyObj* obj);
PyObj* pyList_getItem(PyList* list, PyObj* index);
void pyList_setItem(PyList* list, PyObj* index, PyObj* item);

#endif //PY_LIST_H
