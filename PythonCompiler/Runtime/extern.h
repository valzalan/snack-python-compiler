#ifndef EXTERN_H
#define EXTERN_H

#include "object.h"

//TODO: Rename to fatal?
extern void panic() __attribute__((noreturn));
extern PyObject* call_func(void* func, int64_t argc, PyObject** argv);

#endif //EXTERN_H
