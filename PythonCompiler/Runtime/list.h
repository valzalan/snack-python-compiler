#ifndef LIST_H
#define LIST_H

#include "class.h"
#include "iterable.h"
#include "iterator.h"
#include "object.h"

typedef struct PyList
{
    Iterable base;
    int size;
    PyObject** head;
} PyList;

PyList* list_create(int size, ...);
Class* list_initClass();
void list_append(PyList* list, PyObject* obj);
PyObject* list_getItem(PyList* list, PyObject* index);
void list_setItem(PyList* list, PyObject* index, PyObject* item);
PyList* list_getSlice(PyList* list, PyObject* start, PyObject* end, PyObject* step);
bool list_contains(PyList* list, PyObject* obj);
PyObject* list_next(Iterator* iterator);
int list_getIndex(PyList* list, PyObject* obj);
void list_print(PyList* list);

#endif //LIST_H
