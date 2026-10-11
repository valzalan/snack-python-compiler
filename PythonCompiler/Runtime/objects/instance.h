#ifndef INSTANCE_H
#define INSTANCE_H
#include "dict.h"
#include "type.h"

typedef struct Instance {
    PyObject base;
    PyType* type;
    PyDict* attrs;
} Instance;

Instance* instance_create(PyType* cls);
//TODO: Maybe attr here can be a char*?
void instance_setAttribute(Instance* self, PyObject* attr, PyObject* value);
PyObject* instance_getAttribute(Instance* self, PyObject* attr);
PyObject* instance_getAttributeOrNull(Instance* self, PyObject* attr);
Instance* instance_copy(Instance* instance);
void instance_print(Instance* obj);

#endif //INSTANCE_H
