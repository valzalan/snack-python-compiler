#ifndef LIST_H
#define LIST_H

#include "iterator.h"
#include "object.h"

typedef struct PyList
{
    PyObject base;
    int size;
    PyObject** head;
} PyList;

PyList* list_create(int size, ...);
void list_append(PyList* list, PyObject* obj);
PyObject* list_getItem(PyList* list, PyObject* index);
void list_setItem(PyList* list, PyObject* index, PyObject* item);
PyObject* list_next(Iterator* iterator, PyList* list);

#endif //LIST_H
