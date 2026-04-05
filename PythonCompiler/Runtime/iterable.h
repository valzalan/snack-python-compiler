#ifndef ITERABLE_H
#define ITERABLE_H
#include "pyList.h"

// class Iterable(object):
//
//     def __init__(self,values):
//         self.values = values
//         self.location = 0
//
//     def __iter__(self):
//         return self
//
//     def next(self):
//         if self.location == len(self.values):
//             raise StopIteration
//         value = self.values[self.location]
//         self.location += 1
//         return value

typedef struct Iterable {
    PyList* values;
    int location;
} Iterable;

Iterable* iter_init(PyList* list);
PyObj* iter_next(Iterable* iter);

#endif //ITERABLE_H
