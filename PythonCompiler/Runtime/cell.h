#ifndef CELL_H
#define CELL_H
#include "objects/object.h"

typedef struct {
    PyObject *value;
} Cell;

Cell* cell_create(PyObject* value);

#endif //CELL_H
