#ifndef SLICE_H
#define SLICE_H
#include "list.h"
#include "object.h"

typedef struct PyList PyList;
typedef struct PyDict PyDict;

extern PyType* sliceType;

//NOTE: This version is guaranteed to have actual values
typedef struct Slice {
    int start;
    int stop;
    int step;
} Slice;

// NOTE: This version is needed for the nullability ("None"-ability)
typedef struct PySlice {
    PyObject base;
    PyObject* start;
    PyObject* stop;
    PyObject* step;
} PySlice;

PySlice* slice_create(int argc, ...);
PyType* slice_createType();
PyObject* slice_new(PyType* type);
PyObject* slice_init(PyObject* obj, PyList* args, PyDict* kwargs);
void slice_normalize(Slice* result, int size, PySlice* slice);
int slice_size_i(int start, int end, int step);
int slice_size(Slice* slice);
void slice_print(PySlice* slice);

#endif //SLICE_H
