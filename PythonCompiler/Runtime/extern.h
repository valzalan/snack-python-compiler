#ifndef EXTERN_H
#define EXTERN_H

#include "objects/object.h"

//TODO: Rename to fatal?
extern void panic() __attribute__((noreturn));
extern PyObject* call_native(void* func, int64_t argc, PyObject** argv);

#endif //EXTERN_H
