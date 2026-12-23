#include "none.h"
#include "type.h"

PyType* noneType;

void none_initType() {
    type_initFor(noneType, "NoneType", 1, objType);
    noneType->str = none_str;
}

PyString* none_str(PyObject* obj) {
    return str_create("None");
}
