#ifndef OBJECT_H
#define OBJECT_H

#include <stdbool.h>
#include <stdint.h>
#include "comparison.h"
#include "pytype.h"

//TODO: We could add a PyValue struct for boxed values exclusively? PyObjects should be actual objects? Idk it works now quite nicely.
// Yeah PyObject should be the "Instance" struct we have currently? eeh nah
typedef struct PyObject {
    enum PyType type;
    // The union means all these fields share the same bytes of memory!
    union {
        int intValue;
        double floatValue;
        bool boolValue;
        char* stringValue;
        void* ptrValue;
        uint64_t rawBits; // Overlay to read the raw bits
    };
} PyObject;

PyObject* pyObject_create_int(int value);
PyObject* pyObject_create_float(double value);
PyObject* pyObject_create_bool(bool value);
PyObject* pyObject_create_string(char* value);
PyObject* pyObject_create_ptr(void* value);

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
PyObject* pyObject_and(PyObject* a, PyObject* b);
PyObject* pyObject_or(PyObject* a, PyObject* b);

uint64_t pyObject_cmp(enum Comparison cmp, PyObject* a, PyObject* b);

//TODO: Rename to _convert_?
int pyObject_cast_int(PyObject* obj);
double pyObject_cast_float(PyObject* obj);
uint64_t pyObject_cast_bool(PyObject* obj);

PyObject* pyObject_str_concat(PyObject* a, PyObject* b);
PyObject* pyObject_str_multiply(PyObject* a, int n);
PyObject* pyObject_str_charAt(PyObject* str, PyObject* index);

PyObject* pyObject_copy(PyObject* obj);
uint64_t pyObject_hash(PyObject* obj);

#endif //OBJECT_H
