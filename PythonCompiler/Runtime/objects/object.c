#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "object.h"
#include "runtime.h"
#include "comparison.h"
#include "extern.h"
#include "set.h"
#include "string.h"
#include "util.h"

PyObject* pyObject_create_int(int64_t value) {
    debugPrint("pyObject_create_int(value: %lld)\n", value);
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = INT;
    result->type = intType;
    result->intValue = value;
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* pyObject_create_float(double value) {
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = FLOAT;
    result->type = floatType;
    result->floatValue = value;
    return result;
}

PyObject* pyObject_create_bool(bool value) {
    PyObject* result = calloc(1, sizeof(PyObject));
    result->typeTag = BOOL;
    result->type = boolType;
    result->boolValue = value;
    return result;
}

PyObject* pyObject_add(PyObject* a, PyObject* b) {
    if (a->typeTag == STRING || b->typeTag == STRING) {
        return (PyObject*) str_concat(a, b);
    }
    if (a->typeTag == LIST && b->typeTag == LIST) {
        return list_concat(a, b);
    }

    PyObject* result = malloc(sizeof(PyObject));
    bool hasFloat = a->typeTag == FLOAT || b->typeTag == FLOAT;
    if (hasFloat) {
        result->typeTag = FLOAT;
        result->floatValue = pyObject_cast_float(a) + pyObject_cast_float(b);
    } else {
        result->typeTag = INT;
        result->intValue = pyObject_cast_int(a) + pyObject_cast_int(b);
    }

    return result;
}

PyObject* pyObject_sub(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    bool hasFloat = a->typeTag == FLOAT || b->typeTag == FLOAT;
    if (hasFloat) {
        result->typeTag = FLOAT;
        result->floatValue = pyObject_cast_float(a) - pyObject_cast_float(b);
    } else {
        result->typeTag = INT;
        result->intValue = pyObject_cast_int(a) - pyObject_cast_int(b);
    }
    return result;
}

PyObject* pyObject_mult(PyObject* a, PyObject* b) {
    if (a->typeTag == STRING) {
        return (PyObject*) str_multiply((PyString*) a, pyObject_cast_int(b));
    }
    if (b->typeTag == STRING) {
        return (PyObject*) str_multiply((PyString*) b, pyObject_cast_int(a));
    }
    if (a->typeTag == LIST) {
        return (PyObject*) list_multiply((PyList*) a, pyObject_cast_int(b));
    }
    if (b->typeTag == LIST) {
        return (PyObject*) list_multiply((PyList*) b, pyObject_cast_int(a));
    }

    PyObject* result = malloc(sizeof(PyObject));
    bool hasFloat = a->typeTag == FLOAT || b->typeTag == FLOAT;
    if (hasFloat) {
        result->typeTag = FLOAT;
        result->floatValue = pyObject_cast_float(a) * pyObject_cast_float(b);
    }
    else {
        result->typeTag = INT;
        result->intValue = pyObject_cast_int(a) * pyObject_cast_int(b);
    }
    return result;
}

PyObject* pyObject_div(PyObject* a, PyObject* b) {
    return pyObject_create_float(pyObject_cast_float(a) / pyObject_cast_float(b));
}

PyObject* pyObject_floorDiv(PyObject* a, PyObject* b) {
    bool hasFloat = a->typeTag == FLOAT || b->typeTag == FLOAT;
    if (hasFloat) {
        return pyObject_create_float(floor(pyObject_cast_float(a) / pyObject_cast_float(b)));
    }
    return pyObject_create_int(pyObject_cast_int(a) / pyObject_cast_int(b));
}

PyObject* pyObject_mod(PyObject* a, PyObject* b) {
    bool hasFloat = a->typeTag == FLOAT || b->typeTag == FLOAT;
    if (hasFloat) {
        return pyObject_create_float(fmod(pyObject_cast_float(a), pyObject_cast_float(b)));
    }
    return pyObject_create_int(pyObject_cast_int(a) % pyObject_cast_int(b));
}

PyObject* pyObject_pow(PyObject* a, PyObject* b) {
    bool hasFloat = a->typeTag == FLOAT || b->typeTag == FLOAT;
    if (hasFloat || (b->typeTag == INT && b->intValue < 0)) {
        return pyObject_create_float(pow(pyObject_cast_float(a), pyObject_cast_float(b)));
    }
    if (a->typeTag == INT && b->typeTag == INT) {
        return pyObject_create_int(pow(pyObject_cast_int(a), pyObject_cast_int(b)));
    }

    printf("RUNTIME ERROR: Power operator not defined for types.");
    panic();
}

PyObject* pyObject_bitAnd(PyObject* a, PyObject* b) {
    if (a->typeTag != INT || b->typeTag != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = INT;
    result->intValue = a->intValue & b->intValue;
    return result;
}

PyObject* pyObject_bitOr(PyObject* a, PyObject* b) {
    if (a->typeTag != INT || b->typeTag != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = INT;
    result->intValue = a->intValue | b->intValue;
    return result;
}

PyObject* pyObject_bitXor(PyObject* a, PyObject* b) {
    if (a->typeTag != INT || b->typeTag != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = INT;
    result->intValue = a->intValue ^ b->intValue;
    return result;
}

PyObject* pyObject_lshift(PyObject* a, PyObject* b) {
    if (a->typeTag != INT || b->typeTag != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = INT;
    result->intValue = a->intValue << b->intValue;
    return result;
}

PyObject* pyObject_rshift(PyObject* a, PyObject* b) {
    if (a->typeTag != INT || b->typeTag != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = INT;
    result->intValue = a->intValue >> b->intValue;
    return result;
}

PyObject* pyObject_neg(PyObject* obj) {
    PyObject* result = malloc(sizeof(PyObject));
    if (obj->typeTag == INT) {
        result->typeTag = INT;
        result->intValue = -obj->intValue;
    } else if(obj->typeTag == FLOAT) {
        result->typeTag = FLOAT;
        result->floatValue = -obj->floatValue;
    }
    else {
        printf("RUNTIME ERROR: Value must be a number.\n");
        panic();
    }
    return result;
}

PyObject* pyObject_invert(PyObject* obj) {
    if (obj->typeTag != INT) {
        printf("RUNTIME ERROR: Value must be an integer.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = INT;
    result->intValue = ~obj->intValue;
    return result;
}

PyObject* pyObject_not(PyObject* obj) {
    PyObject* result = malloc(sizeof(PyObject));
    result->typeTag = BOOL;
    result->boolValue = !pyObject_convertToBool(obj);
    return result;
}

PyObject* pyObject_and(PyObject* a, PyObject* b) {
    //TODO: Do we have to copy? Because pyObjects are actually variables??
    // Cpython has a PyVarObject thing. This distinction might become important. Regular PyObjects might actually just be simple values
    // x = a and b would make x and a point to the same pyObj?
    // That might not be a problem with primitives?
    return pyObject_convertToBool(a) ? pyObject_copy(b) : pyObject_copy(a);
}

PyObject* pyObject_or(PyObject* a, PyObject* b) {
    return pyObject_convertToBool(a) ? pyObject_copy(a) : pyObject_copy(b);
}

//TODO: Should there be a different int cast that truncates floats for example?
//TODO: How to name? is it cast or coerce? or just convert?
//TODO: This should be convertToInt? Or just pyObject_toInt?
int64_t pyObject_cast_int(PyObject* obj) {
    debugPrint("pyObject_cast_int(obj: %p)\n", obj);
    switch (obj->typeTag) {
        case BOOL:
            return obj->boolValue ? 1 : 0;
        case INT:
            return obj->intValue;
        default:
            printf("RUNTIME ERROR: Type %d can not be interpreted as an integer!\n", obj->typeTag);
            panic();
    }
}

double pyObject_cast_float(PyObject* obj) {
    switch (obj->typeTag) {
        case BOOL:
            return obj->boolValue ? 1 : 0;
        case INT:
            return obj->intValue;
        case FLOAT:
            return obj->floatValue;
        default:
            printf("RUNTIME ERROR: Type %d can not be interpreted as a float!\n", obj->typeTag);
            panic();
    }
}

PyObject* pyObject_convertToBoolObj(PyObject* obj) {
    return pyObject_convertToBool(obj) ? trueObject : falseObject;
}

uint64_t pyObject_convertToBool(PyObject* obj) {
    if (obj == NULL) return false;

    switch (obj->typeTag) {
        case NONE: return false;
        case STRING:
            PyString* str = (PyString*)obj;
            return str->codePointLength;
        case FLOAT:
            //NOTE: -0.0 is considered false, but it has the sign bit set, so rawBits != 0 would fail
            return obj->floatValue != 0.0;
        case LIST:
            PyList* list = (PyList*)obj;
            return list->size > 0;
        case TUPLE:
            PyTuple* tuple = (PyTuple*)obj;
            return tuple->size > 0;
        case DICT:
            PyDict* dict = (PyDict*)obj;
            return dict->size > 0;
        case SET:
            PySet* set = (PySet*)obj;
            return set->size > 0;
        default:
            return obj->rawBits;
    }
}

bool pyObject_eq(PyObject* a, PyObject* b) {
    if (a->typeTag == NONE || b->typeTag == NONE) {
        return a->typeTag == b->typeTag;
    }
    switch (a->typeTag) {
        case INT:
            return a->intValue == b->intValue;
        case FLOAT:
            return a->floatValue == b->floatValue;
        case BOOL:
            return a->boolValue == b->boolValue;
        case STRING:
            PyString* strA = (PyString*) a;
            PyString* strB = (PyString*) b;
            return strcmp(strA->data, strB->data) == 0;
        default:
            printf("RUNTIME ERROR: Equality between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_lt(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return a->intValue < b->intValue;
        case FLOAT:
            return a->floatValue < b->floatValue;
        case BOOL:
            return a->boolValue < b->boolValue;
        default:
            printf("RUNTIME ERROR: '<' comparison between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_lte(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return a->intValue <= b->intValue;
        case FLOAT:
            return a->floatValue <= b->floatValue;
        case BOOL:
            return a->boolValue <= b->boolValue;
        default:
            printf("RUNTIME ERROR: '<=' comparison between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_gt(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return a->intValue > b->intValue;
        case FLOAT:
            return a->floatValue > b->floatValue;
        case BOOL:
            return a->boolValue > b->boolValue;
        default:
            printf("RUNTIME ERROR: '>' comparison between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_gte(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return a->intValue >= b->intValue;
        case FLOAT:
            return a->floatValue >= b->floatValue;
        case BOOL:
            return a->boolValue >= b->boolValue;
        default:
            printf("RUNTIME ERROR: '>=' comparison between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_in(PyObject* a, PyObject* b) {
    switch (b->typeTag) {
        case LIST:
            return list_contains((PyList*) b, a);
        case DICT:
            return dict_containsKey((PyDict*) b, a);
        case SET:
            return set_contains((PySet*) b, a);
        case TUPLE:
            return tuple_contains((PyTuple*) b, a);
        case STRING: {
            if (a->typeTag == STRING) {
                return str_containsSubstr((PyString*) b, (PyString*) a);
            }
            printf("RUNTIME ERROR: operand must be string, not yet implemented! Conversion?\n");
            panic();
        }
        default:
            printf("RUNTIME ERROR: 'in' operation with type %d is not supported!\n", b->typeTag);
            panic();
    }
}

PyObject* pyObject_cmp_obj(enum Comparison cmp, PyObject* a, PyObject* b) {
    return pyObject_cmp(cmp, a, b) ? trueObject : falseObject;
}

uint64_t pyObject_cmp(enum Comparison cmp, PyObject* a, PyObject* b) {
    switch (cmp) {
        case EQ:
            return pyObject_eq(a, b);
        case NOT_EQ:
            return !pyObject_eq(a, b);
        case LT:
            return pyObject_lt(a, b);
        case LTE:
            return pyObject_lte(a, b);
        case GT:
            return pyObject_gt(a, b);
        case GTE:
            return pyObject_gte(a, b);
        case IN:
            return pyObject_in(a, b);
        case NOT_IN:
            return !pyObject_in(a, b);
        case IS:
            return a == b;
        case IS_NOT:
            return a != b;
        default:
            printf("RUNTIME ERROR: Invalid comparison type: %d!\n", cmp);
            panic();
    }
}

PyObject* pyObject_copy(PyObject* obj) {
    PyObject* copy = malloc(sizeof(PyObject));
    copy->typeTag = obj->typeTag;
    copy->rawBits = obj->rawBits;
    return copy;
}

uint64_t pyObject_hash(PyObject* obj) {
    switch (obj->typeTag) {
        case NONE:
            // Fixed large, arbitrary number
            return 0xFCA86420;
        case STRING: {
            PyString* str = (PyString*) obj;
            return hash_string(str->data, str->byteLength);
        }
        case BOOL:
            return obj->boolValue ? 1 : 0;
        case INT: {
            int64_t value = obj->intValue;
            //NOTE: hash(-1) == hash(-2)
            if (value == -1) return -2;
            return value;
        }
        case FLOAT: {
            double value = obj->floatValue;
            // normalize -0.0
            if (value == 0.0) value = 0.0;
            uint64_t bits;
            memcpy(&bits, &value, sizeof(bits));
            // splitmix64 finalizer: smears the high bits down into the low bits,
            // so integral floats no longer all land in bucket 0 either
            bits ^= bits >> 33;
            bits *= 0xff51afd7ed558ccdULL;
            bits ^= bits >> 33;
            return bits;
        }
        default:
            error_fmt("Hashing type %d is not supported!", obj->typeTag);
    }
}