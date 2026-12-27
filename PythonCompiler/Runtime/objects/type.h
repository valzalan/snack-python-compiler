#ifndef CLASS_H
#define CLASS_H
#include "dict.h"
#include "string.h"
#include "tuple.h"

#define NOT_IMPLEMENTED ((PyObject*) -1)

extern PyType* typeType;

typedef PyObject* (*CallFn)(PyType*, PyList*, PyDict*);
typedef PyObject* (*InitFn)(PyObject*, PyList*, PyDict*);
// TODO: ()(PyType* type, PyList* args, PyDict* kwargs)??
typedef PyObject* (*NewFn)(PyType*);
typedef PyObject* (*BinOpFn)(PyObject*, PyObject*);
typedef PyObject* (*UnaryOpFn)(PyObject*);
typedef PyObject* (*GetAttrFn)(PyObject*, PyObject*);
typedef void (*SetAttrFn)(PyObject*, PyObject*, PyObject*);
typedef PyString* (*StrFn)(PyObject*);

typedef struct PyType {
    PyObject base;
    //TODO: This should be extended with module name as well for user defined types. Maybe we should add a separate moduleName field?
    char* name;
    //TODO: Could be useful for a generalized _new?
    // size_t size;
    bool hasDict;
    PyTuple* bases;
    PyTuple* mro;
    //TODO: Why do i need this? Bc of this: type(type) is type!?
    // PyType* type;

    CallFn call;
    NewFn _new;
    InitFn init;
    GetAttrFn getattr;
    SetAttrFn setattr;
    StrFn str;
    StrFn repr;

    BinOpFn add;
    BinOpFn sub;
    BinOpFn mult;
    BinOpFn div;
    BinOpFn floorDiv;
    BinOpFn mod;
    BinOpFn pow;
    BinOpFn bitAnd;
    BinOpFn bitOr;
    BinOpFn bitXor;
    BinOpFn lshift;
    BinOpFn rshift;

    UnaryOpFn neg;
    UnaryOpFn invert;
    //TODO: This doesn't need to be slot?
    // UnaryOpFn not;

} PyType;

void type_initType();
PyObject* type_new(PyType* type);
PyObject* type_init(PyObject* obj, PyList* args, PyDict* kwargs);
void type_initFor(PyType* type, char* name, int baseCount, ...);
PyType* type_create(char* name, int baseCount, ...);
PyType* type_createUserType(char* name, int baseCount, ...);
void type_setAttribute(PyObject* obj, PyObject* attr, PyObject* value);
PyObject* type_getAttribute(PyObject* obj, PyObject* attr);
PyObject* type_getAttributeOrNull(PyObject* obj, PyObject* attr);
PyObject* type_call(PyType* type, PyList* args, PyDict* kwargs);
void type_print(PyType* type);
PyString* type_repr(PyObject* obj);
PyTuple* type_computeMro(PyType* type);
void type_inheritFrom(PyType* type, PyType* parent);

#endif //CLASS_H
