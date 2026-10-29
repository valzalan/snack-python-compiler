#ifndef OBJECT_H
#define OBJECT_H

#include <stdint.h>
#include "comparison.h"
#include "PyTypeEnum.h"

typedef struct PyType PyType;
typedef struct PyDict PyDict;

extern PyType* objType;

//TODO: We could add a PyValue struct for boxed values exclusively? PyObjects should be actual objects? Idk it works now quite nicely.
// Yeah PyObject should be the "Instance" struct we have currently? eeh nah
typedef struct PyObject {
    //TODO: Why not have both? I think we can keep a typeTag too for easy switching?
    enum PyTypeEnum typeTag;
    PyType* type;
    //TODO: Maybe this makes sense?
    PyDict* attrs;
    // union {
        // int64_t intValue;
        // double floatValue;
        // bool boolValue;
        // uint64_t rawBits; // Overlay to read the raw bits
    // };
} PyObject;

// PyObject* pyObject_create_int(int64_t value);
// PyObject* pyObject_create_float(double value);
// PyObject* pyObject_create_bool(bool value);
PyType* obj_createType();
PyObject* obj_new();
void obj_setAttribute(PyObject* self, PyObject* attr, PyObject* value);
PyObject* obj_getAttribute(PyObject* self, PyObject* attr);
PyObject* obj_getAttributeOrNull(PyObject* self, PyObject* attr);

PyObject* pyObject_add(PyObject* a, PyObject* b);
PyObject* pyObject_sub(PyObject* a, PyObject* b);
PyObject* pyObject_mult(PyObject* a, PyObject* b);
PyObject* pyObject_div(PyObject* a, PyObject* b);
PyObject* pyObject_floorDiv(PyObject* a, PyObject* b);
PyObject* pyObject_mod(PyObject* a, PyObject* b);
PyObject* pyObject_pow(PyObject* a, PyObject* b);
PyObject* pyObject_bitAnd(PyObject* a, PyObject* b);
PyObject* pyObject_bitOr(PyObject* a, PyObject* b);
PyObject* pyObject_bitXor(PyObject* a, PyObject* b);
PyObject* pyObject_lshift(PyObject* a, PyObject* b);
PyObject* pyObject_rshift(PyObject* a, PyObject* b);

PyObject* pyObject_neg(PyObject* obj);
PyObject* pyObject_invert(PyObject* obj);
PyObject* pyObject_not(PyObject* obj);

PyObject* pyObject_cmp_obj(enum Comparison cmp, PyObject* a, PyObject* b);
uint64_t pyObject_cmp(enum Comparison cmp, PyObject* a, PyObject* b);
bool pyObject_eq(PyObject* a, PyObject* b);

int64_t pyObject_convertToInt(PyObject* obj);
double pyObject_convertToFloat(PyObject* obj);
uint64_t pyObject_convertToBool(PyObject* obj);
PyObject* pyObject_convertToBoolObj(PyObject* obj);
uint64_t pyObject_hash(PyObject* obj);

PyObject* obj_copy(PyObject* obj);
void obj_print(PyObject* obj);

#endif //OBJECT_H
