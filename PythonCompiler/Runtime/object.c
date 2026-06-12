#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "object.h"
#include "runtime.h"
#include "comparison.h"
#include "extern.h"
#include "util.h"

PyObject* pyObject_create_int(int value) {
    debugPrint("pyObject_create_int(value: %d)\n", value);
    PyObject* result = malloc(sizeof(PyObject));
    result->type = INT;
    result->intValue = value;
    debugPrint("result: %p\n", result);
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
    debugPrint("pyObject_create_string(value: %p)\n", value);
    PyObject* result = malloc(sizeof(PyObject));
    result->type = STRING;
    result->stringValue = value;
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* pyObject_create_ptr(void* value) {
    debugPrint("pyObject_create_ptr(value: %p)\n", value);
    PyObject* result = malloc(sizeof(PyObject));
    result->type = FUNCTION;
    result->ptrValue = value;
    debugPrint("result: %p\n", result);
    return result;
}

PyObject* pyObject_str_concat(PyObject* a, PyObject* b) {
    if (a->type != STRING || b->type != STRING) {
        printf("RUNTIME ERROR: String concatenation requires both types to be strings!");
        panic();
    }
    PyObject* result = malloc(sizeof(PyObject));
    result->type = STRING;
    result->stringValue = malloc(strlen(a->stringValue) + strlen(b->stringValue) + 1);
    strcpy(result->stringValue, a->stringValue);
    strcat(result->stringValue, b->stringValue);
    return result;
}

PyObject* pyObject_str_multiply(PyObject* a, int n) {
    PyObject* result = malloc(sizeof(PyObject));
    result->type = STRING;
    result->stringValue = malloc(strlen(a->stringValue) * n + 1);
    for (int i = 0; i < n; i++) {
        strcat(result->stringValue, a->stringValue);
    }
    return result;
}

PyObject* pyObject_str_charAt(PyObject* strObj, PyObject* indexObj) {
    int index = convertToIndex(indexObj, strlen(strObj->stringValue));
    char* charStr = malloc(sizeof(char) * 2);
    charStr[0] = strObj->stringValue[index];
    charStr[1] = '\0';
    return pyObject_create_string(charStr);
}

PyObject* pyObject_add(PyObject* a, PyObject* b) {
    if (a->type == STRING || b->type == STRING) {
        return pyObject_str_concat(a, b);
    }

    PyObject* result = malloc(sizeof(PyObject));
    bool hasFloat = a->type == FLOAT || b->type == FLOAT;
    if (hasFloat) {
        result->type = FLOAT;
        result->floatValue = pyObject_cast_float(a) + pyObject_cast_float(b);
    }
    else {
        result->type = INT;
        result->intValue = pyObject_cast_int(a) + pyObject_cast_int(b);
    }

    return result;
}

PyObject* pyObject_sub(PyObject* a, PyObject* b) {
    PyObject* result = malloc(sizeof(PyObject));
    bool hasFloat = a->type == FLOAT || b->type == FLOAT;
    if (hasFloat) {
        result->type = FLOAT;
        result->floatValue = pyObject_cast_float(a) - pyObject_cast_float(b);
    }
    else {
        result->type = INT;
        result->intValue = pyObject_cast_int(a) - pyObject_cast_int(b);
    }
    return result;
}

PyObject* pyObject_mult(PyObject* a, PyObject* b) {
    if (a->type == STRING) {
        return pyObject_str_multiply(a, pyObject_cast_int(b));
    }
    if (b->type == STRING) {
        return pyObject_str_multiply(b, pyObject_cast_int(a));
    }

    PyObject* result = malloc(sizeof(PyObject));
    bool hasFloat = a->type == FLOAT || b->type == FLOAT;
    if (hasFloat) {
        result->type = FLOAT;
        result->floatValue = pyObject_cast_float(a) * pyObject_cast_float(b);
    }
    else {
        result->type = INT;
        result->intValue = pyObject_cast_int(a) * pyObject_cast_int(b);
    }
    return result;
}

PyObject* pyObject_div(PyObject* a, PyObject* b) {
    return pyObject_create_float(pyObject_cast_float(a) / pyObject_cast_float(b));
}

PyObject* pyObject_floorDiv(PyObject* a, PyObject* b) {
    bool hasFloat = a->type == FLOAT || b->type == FLOAT;
    if (hasFloat) {
        return pyObject_create_float(floor(pyObject_cast_float(a) / pyObject_cast_float(b)));
    }
    return pyObject_create_int(pyObject_cast_int(a) / pyObject_cast_int(b));
}

PyObject* pyObject_mod(PyObject* a, PyObject* b) {
    bool hasFloat = a->type == FLOAT || b->type == FLOAT;
    if (hasFloat) {
        return pyObject_create_float(fmod(pyObject_cast_float(a), pyObject_cast_float(b)));
    }
    return pyObject_create_int(pyObject_cast_int(a) % pyObject_cast_int(b));
}

PyObject* pyObject_pow(PyObject* a, PyObject* b) {
    bool hasFloat = a->type == FLOAT || b->type == FLOAT;
    if (hasFloat || (b->type == INT && b->intValue < 0)) {
        return pyObject_create_float(pow(pyObject_cast_float(a), pyObject_cast_float(b)));
    }
    if (a->type == INT && b->type == INT) {
        return pyObject_create_int(pow(pyObject_cast_int(a), pyObject_cast_int(b)));
    }

    printf("RUNTIME ERROR: Power operator not defined for types.");
    panic();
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
    // Cpython has a PyVarObject thing. This distinction might become important. Regular PyObjects might actually just be simple values
    // x = a and b would make x and a point to the same pyObj?
    // That might not be a problem with primitives?
    return pyObject_cast_bool(a) ? pyObject_copy(b) : pyObject_copy(a);
}

PyObject* pyObject_or(PyObject* a, PyObject* b) {
    return pyObject_cast_bool(a) ? pyObject_copy(a) : pyObject_copy(b);
}

//TODO: Should there be a different int cast that truncates floats for example?
//TODO: How to name? is it cast or coerce? or just convert?
int pyObject_cast_int(PyObject* obj) {
    debugPrint("pyObject_cast_int(obj: %p)\n", obj);
    switch (obj->type) {
        case BOOL:
            return obj->boolValue ? 1 : 0;
        case INT:
            return obj->intValue;
        default:
            printf("RUNTIME ERROR: Value can not be interpreted as an integer!\n");
            panic();
    }
}

double pyObject_cast_float(PyObject* obj) {
    switch (obj->type) {
        case BOOL:
            return obj->boolValue ? 1 : 0;
        case INT:
            return obj->intValue;
        case FLOAT:
            return obj->floatValue;
        default:
            printf("RUNTIME ERROR: Value can not be interpreted as a float!\n");
            panic();
    }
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

//TODO: Maybe something like this?
// void pyObject_call(PyObject* obj, int argc, ...)
// void pyObject_call(PyObject* obj) {
//     debugPrint("pyObject_call(obj: %p)\n", obj);
//     switch (obj->type) {
//         case FUNCTION:
//             void (*fptr)() = obj->ptrValue;
//             fptr();
//             break;
//         case CLASS:
//             // Class* cls = obj->ptrValue;
//             // cls->initMethodPtr();
//             break;
//         default:
//             printf("RUNTIME ERROR: Object type is not callable!\n");
//             panic();
//     }
// }

void* pyObject_get_callable(PyObject* obj) {
    debugPrint("pyObject_call(obj: %p)\n", obj);
    switch (obj->type) {
        case FUNCTION:
            return obj->ptrValue;
            break;
        case CLASS:
            Class* cls = obj->ptrValue;
            Instance* instance = instance_create(cls);
            //TODO: Init method?
            // cls->initMethodPtr();
            // We need to return a function ptr. OR just do the actual dispatching?
            return instance;
            break;
        default:
            printf("RUNTIME ERROR: Object type is not callable!\n");
            panic();
    }
}


unsigned long hash_string(char* str) {
    unsigned long hash = 5381;
    int c;

    // Cast to unsigned char* to ensure character values are treated as positive integers
    unsigned char *u_str = (unsigned char *) str;

    while ((c = *u_str++)) {
        hash = ((hash << 5) + hash) + c;
    }
    return hash;
}

uint64_t hash_numeric(double canonicalValue) {
    // Handle -0.0 vs 0.0 (they have different bits but are equal)
    if (canonicalValue == 0.0) canonicalValue = 0.0;

    uint64_t bits;
    memcpy(&bits, &canonicalValue, sizeof(uint64_t));
    return bits;
}

//TODO: Refine hashing to handle edge-cases
// NOTE: Actual Python handles this by hashing numbers based on their value modulo a large prime (2^61 - 1 on 64-bit systems).
// This ensures that 1, 1.0, and even complex numbers with zero imaginary parts result in the same hash.
uint64_t pyObject_hash(PyObject* obj) {
    switch (obj->type) {
        case STRING:
            return hash_string(obj->stringValue);
        case INT:
            return hash_numeric(obj->intValue);
        case FLOAT:
            return hash_numeric(obj->floatValue);
        case BOOL:
            return hash_numeric(obj->boolValue);
        default:
            printf("RUNTIME ERROR: Hashing type %d is not supported!\n", obj->type);
            panic();
    }
}