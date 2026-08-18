#ifndef UTIL_H
#define UTIL_H

#include "object.h"

int max(int a, int b);
int min(int a, int b);
int convertToIndex(PyObject* obj, int size, bool clamp);
unsigned long hash_string(char* str, int length);
uint64_t hash_numeric(double canonicalValue);
void** allocate_ptr_array(int count, ...);
int utf8_width(char lead);
int utf8_count(char* str, int byteLength);

#endif //UTIL_H
