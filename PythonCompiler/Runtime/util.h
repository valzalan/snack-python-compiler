#ifndef UTIL_H
#define UTIL_H

#include "object.h"

typedef struct Slice
{
    int start;
    int end;
    int step;
} Slice;

int max(int a, int b);
int min(int a, int b);
int convertToIndex(PyObject* obj, int size, bool clamp);
void normalizeSlice(Slice* result, int size, PyObject* start, PyObject* end, PyObject* step);
int sizeOfSlice_int(int start, int end, int step);
int sizeOfSlice(Slice* slice);
unsigned long hash_string(char* str);
uint64_t hash_numeric(double canonicalValue);
void** allocate_ptr_array(int count, ...);

#endif //UTIL_H
