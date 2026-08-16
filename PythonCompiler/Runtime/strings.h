#ifndef STRINGS_H
#define STRINGS_H
#include "object.h"
#include "slice.h"

PyObject* str_concat(PyObject* a, PyObject* b);
PyObject* str_multiply(PyObject* a, int n);
PyObject* str_charAt(PyObject* strObj, PyObject* indexObj);
PyObject* str_slice(PyObject* str, PySlice* slice);

#endif //STRINGS_H