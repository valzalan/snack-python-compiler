#ifndef UTIL_H
#define UTIL_H
#include "object.h"

int max(int a, int b);
int convertToIndex(PyObject* obj, int size);
PyObject** createArray(int size, ...);

#endif //UTIL_H
