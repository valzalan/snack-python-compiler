#ifndef RANDOM_H
#define RANDOM_H
#include "objects/module.h"

Module* random_initModule();
unsigned int random_entropy();
void random_seed(PyObject* a);
PyObject* random_random();
PyObject* random_randint(PyObject* a, PyObject* b);

#endif //RANDOM_H
