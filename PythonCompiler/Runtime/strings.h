#ifndef STRINGS_H
#define STRINGS_H
#include "object.h"

PyObject* str_concat(PyObject* a, PyObject* b);
PyObject* str_multiply(PyObject* a, int n);
PyObject* str_charAt(PyObject* strObj, PyObject* indexObj);
PyObject* str_slice(PyObject* str, PyObject* start, PyObject* end, PyObject* step);

#endif //STRINGS_H