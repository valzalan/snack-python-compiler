#ifndef UTIL_H
#define UTIL_H

#include "objects/type.h"
#include "objects/function.h"
#include "objects/module.h"
#include "objects/object.h"
#include "objects/list.h"

int64_t max(int64_t a, int64_t b);
int64_t min(int64_t a, int64_t b);
int64_t ipow(int64_t base, int64_t exp);
int convertToIndex(PyObject* obj, int size, bool clamp);
unsigned long hash_string(char* str, int length);
uint64_t hash_numeric(double canonicalValue);
void** allocate_ptr_array(int count, ...);
void registerMethod(PyType* cls, char* name, void* func);
void registerMethodWithParams(PyType* cls, char* name, void* func, Signature* sig);
void registerBuiltinFunc(Module* builtins, char* name, void* funcPtr);
void registerBuiltinFuncWithParams(Module* module, char* name, void* funcPtr, Signature* sig);
void checkArgCount(PyList* args, int min, int max);
void checkKeywordArgs(PyDict* kwargs, PyList* names);
void checkArgType(PyObject* arg, PyType* type);
void inheritFrom(PyType* type, PyType* parent);
__attribute__((format(printf, 1, 2)))
char* format_str(const char* fmt, ...);

#endif //UTIL_H
