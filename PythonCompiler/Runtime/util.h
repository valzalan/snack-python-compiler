#ifndef UTIL_H
#define UTIL_H

#include "objects/class.h"
#include "objects/module.h"
#include "objects/object.h"
#include "objects/list.h"

int64_t max(int64_t a, int64_t b);
int64_t min(int64_t a, int64_t b);
int convertToIndex(PyObject* obj, int size, bool clamp);
unsigned long hash_string(char* str, int length);
uint64_t hash_numeric(double canonicalValue);
void** allocate_ptr_array(int count, ...);
void registerMethod(Class* cls, char* name, void* func);
void registerMethodWithParams(Class* cls, char* name, void* func, PyList* posOnlyParams, PyList* standardParams, PyList* defaults);
void registerBuiltinFunction(Module* module, char* name, void* funcPtr, PyList* posOnlyParams, PyList* standardParams, PyList* defaults);

#endif //UTIL_H
