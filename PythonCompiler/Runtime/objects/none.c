#include "none.h"
#include "type.h"

PyType* noneType;

void none_initType() {
    type_initFor(noneType, "NoneType", 1, objType);
    noneType->repr = none_repr;
}

PyString* none_repr(PyObject* obj) {
    return str_create("None");
}
