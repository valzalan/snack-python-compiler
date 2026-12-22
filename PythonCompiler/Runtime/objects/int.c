#include "int.h"

#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include "float.h"
#include "runtime.h"
#include "type.h"
#include "util.h"
#include "modules/builtins.h"

PyType* intType;

PyType* int_createType() {
    PyType* type = type_create("int", 1, objType);
    inheritFrom(type, objType);
    type->_new = int_new;
    type->init = int_init;
    type->str = int_str;
    type->add = int_add;
    type->sub = int_sub;
    type->mult = int_mult;
    type->div = int_div;
    type->floorDiv = int_floorDiv;
    type->mod = int_mod;
    type->pow = int_pow;
    type->bitAnd = int_bitAnd;
    type->bitOr = int_bitOr;
    type->bitXor = int_bitXor;
    type->lshift = int_lshift;
    type->rshift = int_rshift;
    type->neg = int_neg;
    type->invert = int_invert;
    return type;
}

PyObject* int_new(PyType* type) {
    debugPrint("int_new()\n");
    PyInt* result = calloc(1, sizeof(PyInt));
    result->base.typeTag = INT;
    result->base.type = intType;
    debugPrint("result: %p\n", result);
    return result;
}

PyInt* int_newFrom(int64_t value) {
    debugPrint("int_newFrom(value: %ld)\n", value);
    PyInt* result = calloc(1, sizeof(PyInt));
    result->base.typeTag = INT;
    result->base.type = intType;
    result->value = value;
    debugPrint("result: %p\n", result);
    return result;
}

// class int(number=0, /)
// class int(string, /, base=10)
PyObject* int_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("int_init(int: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    PyInt* result = (PyInt*) obj;

    checkArgCount(args, 0, 2);
    checkKeywordArgs(kwargs, list_fromStrings(1, "base"));

    int base = 10;
    bool hasBase = dict_containsKeyStr(kwargs, "base");
    if (hasBase) {
        PyObject* value = kwargs->values[0];
        checkArgType(value, intType);
        base = (int) ((PyInt*) value)->value;
    }

    // int(string, base) — base may also be supplied positionally.
    if (args->size == 2) {
        if (hasBase) {
            error("TypeError: int() got multiple values for argument 'base'");
        }
        PyObject* baseObj = args->head[1];
        checkArgType(baseObj, intType);
        base = (int) ((PyInt*) baseObj)->value;
        hasBase = true;
    }

    if (base != 0 && (base < 2 || base > 36)) {
        error("ValueError: int() base must be >= 2 and <= 36, or 0");
    }

    if (args->size == 0) {
        if (hasBase) {
            error("TypeError: int() missing string argument");
        }
        result->value = 0;
        return result;
    }

    PyObject* arg = args->head[0];

    if (arg->typeTag == STRING) {
        result->value = int_parseString((PyString*) arg, base);
        return result;
    }

    if (hasBase) {
        error("TypeError: int() can't convert non-string with explicit base");
    }

    switch (arg->typeTag) {
        case INT:
            result->value = ((PyInt*) arg)->value;
            break;
        case BOOL:
            result->value = ((PyBool*)arg)->value ? 1 : 0;
            break;
        case FLOAT:
            result->value = (int64_t) ((PyFloat*)arg)->value;
            break;
        default:
            error("TypeError: int() argument must be a string, a bytes-like object or a number");
    }
    return result;
}

static int int_digitValue(char c, int base) {
    int digit;
    if (c >= '0' && c <= '9') digit = c - '0';
    else if (c >= 'a' && c <= 'z') digit = c - 'a' + 10;
    else if (c >= 'A' && c <= 'Z') digit = c - 'A' + 10;
    else return -1;
    return digit < base ? digit : -1;
}

int64_t int_parseString(PyString* str, int base) {
    //TODO: Python strips ASCII whitespace only? str_strip strips non ascii too!
    str = str_strip(str, noneObject);

    char* data = str->data;
    int len = str->byteLength;
    int i = 0;

    if (len == 0) error("ValueError: invalid literal for int");

    bool negative = false;
    if (data[i] == '+' || data[i] == '-') {
        negative = data[i] == '-';
        i++;
    }

    if (base == 0) {
        if (i + 1 < len && data[i] == '0') {
            char c = data[i + 1];
            if (c == 'x' || c == 'X') {
                base = 16;
                i += 2;
            } else if (c == 'o' || c == 'O') {
                base = 8;
                i += 2;
            } else if (c == 'b' || c == 'B') {
                base = 2;
                i += 2;
            } else {
                error("ValueError: invalid literal for int() with base 0");
            }
        } else {
            base = 10;
        }
    }

    int64_t result = 0;
    bool anyDigit = false;
    bool prevDigit = false;

    for (; i < len; i++) {
        char c = data[i];

        if (c == '_') {
            // Underscore is only valid between two digits.
            if (!prevDigit || i + 1 >= len || int_digitValue(data[i + 1], base) < 0) {
                error_fmt("ValueError: invalid literal for int() with base %d", base);
            }
            continue;
        }

        int digit = int_digitValue(c, base);
        if (digit < 0) {
            error_fmt("ValueError: invalid literal for int() with base %d", base);
        }

        anyDigit = true;
        prevDigit = true;

        if (result > (INT64_MAX - digit) / base) {
            error("ValueError: integer literal too large for int64");
        }
        result = result * base + digit;
    }

    if (!anyDigit) {
        error_fmt("ValueError: invalid literal for int() with base %d", base);
    }

    return negative ? -result : result;
}

PyObject* int_add(PyObject* a, PyObject* b) {
    if (a->type == floatType || b->type == floatType) return NOT_IMPLEMENTED;
    return int_newFrom(pyObject_convertToInt(a) + pyObject_convertToInt(b));
}

PyObject* int_sub(PyObject* a, PyObject* b) {
    if (a->type == floatType || b->type == floatType) return NOT_IMPLEMENTED;
    return int_newFrom(pyObject_convertToInt(a) - pyObject_convertToInt(b));
}

PyObject* int_mult(PyObject* a, PyObject* b) {
    if (!builtins_isSubclass(a->type, intType) || !builtins_isSubclass(b->type, intType)) return NOT_IMPLEMENTED;
    return int_newFrom(pyObject_convertToInt(a) * pyObject_convertToInt(b));
}

PyObject* int_div(PyObject* a, PyObject* b) {
    return float_newFrom(pyObject_convertToFloat(a) / pyObject_convertToFloat(b));
}

//NOTE: Python rounds towards -infinity, NOT 0. C "/" rounds towards 0, negative results would differ.
PyObject* int_floorDiv(PyObject* a, PyObject* b) {
    if (a->type == floatType || b->type == floatType) return NOT_IMPLEMENTED;
    int64_t intA = pyObject_convertToInt(a);
    int64_t intB = pyObject_convertToInt(b);
    int64_t q = intA / intB;
    int64_t r = intA % intB;
    if (r != 0 && intA < 0 != intB < 0) {
        q -= 1;
    }
    return int_newFrom(q);
}

//NOTE: ?? We have to keep the divisor's sign instead of the dividend's. (C keeps the dividend?)
PyObject* int_mod(PyObject* a, PyObject* b) {
    if (a->type == floatType || b->type == floatType) return NOT_IMPLEMENTED;

    int64_t intA = pyObject_convertToInt(a);
    int64_t intB = pyObject_convertToInt(b);

    int64_t mod = intA % intB;
    if (mod != 0 && (intA < 0) != (intB < 0)) {
        mod += intB;
    }
    return int_newFrom(mod);
}

PyObject* int_pow(PyObject* a, PyObject* b) {
    if (a->type == floatType || b->type == floatType) return NOT_IMPLEMENTED;
    int64_t intA = pyObject_convertToInt(a);
    int64_t intB = pyObject_convertToInt(b);
    if (intB < 0) {
        return float_newFrom(pow(intA, intB));
    }
    return int_newFrom(ipow(intA, intB));
}

PyObject* int_bitAnd(PyObject* a, PyObject* b) {
    int64_t result = pyObject_convertToInt(a) & pyObject_convertToInt(b);
    if (a->typeTag == BOOL && b->typeTag == BOOL) {
        return (PyObject*) bool_from(result != 0);
    }
    return int_newFrom(result);
}

PyObject* int_bitOr(PyObject* a, PyObject* b) {
    int64_t result = pyObject_convertToInt(a) | pyObject_convertToInt(b);
    if (a->typeTag == BOOL && b->typeTag == BOOL) {
        return (PyObject*) bool_from(result != 0);
    }
    return int_newFrom(result);
}

PyObject* int_bitXor(PyObject* a, PyObject* b) {
    int64_t result = pyObject_convertToInt(a) ^ pyObject_convertToInt(b);
    if (a->typeTag == BOOL && b->typeTag == BOOL) {
        return (PyObject*) bool_from(result != 0);
    }
    return int_newFrom(result);
}

PyObject* int_lshift(PyObject* a, PyObject* b) {
    return int_newFrom(pyObject_convertToInt(a) << pyObject_convertToInt(b));
}

PyObject* int_rshift(PyObject* a, PyObject* b) {
    return int_newFrom(pyObject_convertToInt(a) >> pyObject_convertToInt(b));
}

PyObject* int_neg(PyObject* obj) {
    return int_newFrom(-pyObject_convertToInt(obj));
}

PyObject* int_invert(PyObject* obj) {
    return int_newFrom(~pyObject_convertToInt(obj));
}

void int_print(PyInt* obj) {
    printf("%lld", obj->value);
}

PyString* int_str(PyObject* obj) {
    PyInt* intObj = (PyInt*) obj;
    return str_create(format_str("%lld", intObj->value));
}