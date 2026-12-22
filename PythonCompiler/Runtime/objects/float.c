#include "float.h"

#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include "runtime.h"
#include "type.h"
#include "util.h"

PyType* floatType;

PyType* float_createType() {
    PyType* type = type_create("float", 1, objType);
    inheritFrom(type, objType);
    type->_new = float_new;
    type->init = float_init;
    type->str = float_str;
    type->add = float_add;
    type->sub = float_sub;
    type->mult = float_mult;
    type->div = float_div;
    type->floorDiv = float_floorDiv;
    type->mod = float_mod;
    type->pow = float_pow;
    type->neg = float_neg;
    return type;
}

PyObject* float_new(PyType* type) {
    debugPrint("float_new()\n");
    PyFloat* result = calloc(1, sizeof(PyFloat));
    result->base.typeTag = FLOAT;
    result->base.type = floatType;
    debugPrint("result: %p\n", result);
    return result;
}

PyFloat* float_newFrom(double value) {
    debugPrint("float_newFrom(value: %f)\n", value);
    PyFloat* result = calloc(1, sizeof(PyFloat));
    result->base.typeTag = FLOAT;
    result->base.type = floatType;
    result->value = value;
    debugPrint("result: %p\n", result);
    return result;
}

// class float(number=0.0, /)
// class float(string, /)
PyObject* float_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    PyFloat* result = (PyFloat*) obj;

    checkArgCount(args, 0, 1);
    checkKeywordArgs(kwargs, list_create(0));

    if (args->size == 0) {
        result->value = 0.0;
        return result;
    }

    PyObject* arg = args->head[0];
    switch (arg->typeTag) {
        case INT:
        case BOOL:
        case FLOAT:
            result->value = pyObject_convertToFloat(arg);
            break;
        case STRING:
            result->value = float_parseString((PyString*) arg);
            break;
        default:
            error("TypeError: float() argument must be a string or a real number");
    }
    return result;
}

// TODO: This shouldn't parse!! float("infjunk")
double float_parseString(PyString* str) {
    str = str_strip(str, noneObject);
    str = str_replace(str, str_create("_"), str_create(""), noneObject);
    return strtod(str->data, NULL);
}

PyObject* float_add(PyObject* a, PyObject* b) {
    return float_newFrom(pyObject_convertToFloat(a) + pyObject_convertToFloat(b));
}

PyObject* float_sub(PyObject* a, PyObject* b) {
    return float_newFrom(pyObject_convertToFloat(a) - pyObject_convertToFloat(b));
}

PyObject* float_mult(PyObject* a, PyObject* b) {
    return float_newFrom(pyObject_convertToFloat(a) * pyObject_convertToFloat(b));
}

PyObject* float_div(PyObject* a, PyObject* b) {
    return float_newFrom(pyObject_convertToFloat(a) / pyObject_convertToFloat(b));
}

PyObject* float_floorDiv(PyObject* a, PyObject* b) {
    double floatA = pyObject_convertToFloat(a);
    double floatB = pyObject_convertToFloat(b);

    double mod = fmod(floatA, floatB);
    double div = (floatA - mod) / floatB;
    if (mod != 0.0 && floatB < 0.0 != mod < 0.0) {
        div -= 1.0;
    }
    div = copysign(div, floatA / floatB);
    return float_newFrom(rint(div));
}

//NOTE: ?? We have to keep the divisor's sign instead of the dividend's. (C keeps the dividend?)
PyObject* float_mod(PyObject* a, PyObject* b) {
    double floatA = pyObject_convertToFloat(a);
    double floatB = pyObject_convertToFloat(b);

    double mod = fmod(floatA, floatB);
    if (mod != 0.0 && (floatB < 0.0) != (mod < 0.0)) {
        mod += floatB;
    }
    mod = copysign(mod, floatB);
    return float_newFrom(mod);
}

PyObject* float_pow(PyObject* a, PyObject* b) {
    return float_newFrom(pow(pyObject_convertToFloat(a), pyObject_convertToFloat(b)));
}

PyObject* float_neg(PyObject* obj) {
    return float_newFrom(-pyObject_convertToFloat(obj));
}

void float_print(PyFloat* obj) {
    //TODO: Could use %g, but it prints with scientific notations...
    printf("%f", obj->value);
}

PyString* float_str(PyObject* obj) {
    PyFloat* f = (PyFloat*) obj;
    //TODO: Could use %g, but it prints with scientific notations...
    return str_create(format_str("%f", f->value));
}