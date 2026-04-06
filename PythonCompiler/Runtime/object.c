#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include "object.h"
#include "runtime.h"
#include "comparison.h"
#include "extern.h"

PyObject* pyObject_create_int(int value) {
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = value;
    return result;
}

PyObject* pyObject_create_float(double value) {
    PyObject* result = malloc(sizeof(PyObject));
    result->type = FLOAT;
    result->floatValue = value;
    return result;
}

PyObject* pyObject_create_bool(bool value) {
    PyObject* result = malloc(sizeof(PyObject));
    result->type = BOOL;
    result->boolValue = value;
    return result;
}

PyObject* pyObject_create_string(char* value) {
    PyObject* result = malloc(sizeof(PyObject));
    result->type = STRING;
    result->stringValue = value;
    return result;
}

PyObject* pyObject_add(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue + b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b->floatValue;
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue + b->floatValue;
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b->intValue;
    }
    return result;
}

PyObject* pyObject_sub(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue - b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b->floatValue;
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue - b->floatValue;
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b->intValue;
    }
    return result;
}

PyObject* pyObject_mult(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue * b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b->floatValue;
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue * b->floatValue;
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b->intValue;
    }
    return result;
}

PyObject* pyObject_div(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / (float) b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / b->floatValue;
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / b->floatValue;
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / (float) b->intValue;
    }
    return result;
}

PyObject* pyObject_floorDiv(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue / b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->floatValue / b->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->intValue / b->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->floatValue / b->intValue);
    }
    return result;
}

PyObject* pyObject_mod(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue % b->intValue;
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->floatValue, b->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->intValue, b->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->floatValue, b->intValue);
    }
    return result;
}

PyObject* pyObject_pow(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    if (a->type == INT && b->type == INT) {
        if (b->intValue < 0) {
            result->type = FLOAT;
            result->floatValue = pow(a->intValue, b->intValue);
        }
        else {
            result->type = INT;
            result->intValue = pow(a->intValue, b->intValue);
        }
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = pow(a->floatValue, b->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = pow(a->intValue, b->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = pow(a->floatValue, b->intValue);
    }
    return result;
}

PyObject* pyObject_bitAnd(PyObject* a, PyObject* b) {
    if (a->type != INT || b->type != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = a->intValue & b->intValue;
    return result;
}

PyObject* pyObject_bitOr(PyObject* a, PyObject* b) {
    if (a->type != INT || b->type != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = a->intValue | b->intValue;
    return result;
}

PyObject* pyObject_bitXor(PyObject* a, PyObject* b) {
    if (a->type != INT || b->type != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = a->intValue ^ b->intValue;
    return result;
}

PyObject* pyObject_lshift(PyObject* a, PyObject* b) {
    if (a->type != INT || b->type != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = a->intValue << b->intValue;
    return result;
}

PyObject* pyObject_rshift(PyObject* a, PyObject* b) {
    if (a->type != INT || b->type != INT) {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = a->intValue >> b->intValue;
    return result;
}

PyObject* pyObject_neg(PyObject* obj) {
    PyObject* result = malloc(sizeof(PyObject));
    if (obj->type == INT) {
        result->type = INT;
        result->intValue = -obj->intValue;
    }
    else if(obj->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = -obj->floatValue;
    }
    else {
        printf("RUNTIME ERROR: Value must be a number.\n");
        panic();
    }
    return result;
}

PyObject* pyObject_invert(PyObject* obj) {
    if (obj->type != INT) {
        printf("RUNTIME ERROR: Value must be an integer.\n");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = ~obj->intValue;
    return result;
}

PyObject* pyObject_not(PyObject* obj) {
    PyObject* result = malloc(sizeof(PyObject));
    result->type = BOOL;
    result->boolValue = !pyObject_cast_bool(obj);
    return result;
}

PyObject* pyObject_and(PyObject* a, PyObject* b) {
    //TODO: Do we have to copy? Because pyObjects are actually variables??
    // x = a and b would make x and a point to the same pyObj?
    // That might not be a problem with primitives?
    return pyObject_cast_bool(a) ? pyObject_copy(b) : pyObject_copy(a);
}

PyObject* pyObject_or(PyObject* a, PyObject* b) {
    return pyObject_cast_bool(a) ? pyObject_copy(a) : pyObject_copy(b);
}

//TODO: Should there be a different int cast that truncates floats for example?
int pyObject_cast_int(PyObject* obj) {
    if(obj->type == BOOL) {
        return obj->boolValue ? 1 : 0;
    }
    if(obj->type == INT) {
        return obj->intValue;
    }
    printf("RUNTIME ERROR: Value can not be interpreted as an integer!\n");
    panic();
}

uint64_t pyObject_cast_bool(PyObject* obj) {
    if (obj->type == FLOAT) {
        //NOTE: -0.0 is considered false, but it has the sign bit set, so rawBits != 0 would fail
        return obj->floatValue != 0.0;
    }
    return obj->rawBits;
}

bool pyObject_eq(PyObject* a, PyObject* b) {
    switch (a->type) {
        case INT:
            return a->intValue == b->intValue;
        case FLOAT:
            return a->floatValue == b->floatValue;
        case BOOL:
            return a->boolValue == b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
            panic();
    }
}

bool pyObject_lt(PyObject* a, PyObject* b) {
    switch (a->type) {
        case INT:
            return a->intValue < b->intValue;
        case FLOAT:
            return a->floatValue < b->floatValue;
        case BOOL:
            return a->boolValue < b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
            panic();
    }
}

bool pyObject_lte(PyObject* a, PyObject* b) {
    switch (a->type) {
        case INT:
            return a->intValue <= b->intValue;
        case FLOAT:
            return a->floatValue <= b->floatValue;
        case BOOL:
            return a->boolValue <= b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
            panic();
    }
}

bool pyObject_gt(PyObject* a, PyObject* b) {
    switch (a->type) {
        case INT:
            return a->intValue > b->intValue;
        case FLOAT:
            return a->floatValue > b->floatValue;
        case BOOL:
            return a->boolValue > b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
            panic();
    }
}

bool pyObject_gte(PyObject* a, PyObject* b) {
    switch (a->type) {
        case INT:
            return a->intValue >= b->intValue;
        case FLOAT:
            return a->floatValue >= b->floatValue;
        case BOOL:
            return a->boolValue >= b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
            panic();
    }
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
        default:
            printf("RUNTIME ERROR: Invalid Comparison value!\n");
            panic();
    }
}

PyObject* pyObject_copy(PyObject* obj) {
    PyObject* copy = malloc(sizeof(PyObject));
    copy->type = obj->type;
    copy->rawBits = obj->rawBits;
    return copy;
}