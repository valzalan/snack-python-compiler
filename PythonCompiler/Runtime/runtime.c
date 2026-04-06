#include "runtime.h"
#include "map.h"
#include <stdio.h>
#include <stdlib.h>
#include <math.h>

#include "pyList.h"

Map* objectMap;

// NOTE: It seems like this attribute is not needed anymore
// __attribute__((force_align_arg_pointer))

void startRuntime()
{
    debugPrint("runtime.c:startRuntime\n");

    objectMap = malloc(sizeof(Map));
    objectMap->size = 0;
}

void stopRuntime()
{
    debugPrint("runtime.c:stopRuntime\n");
    // NOTE: We don't have to free because everything is released on program exit automatically
    // TODO: What to do here? something at some point maybe
}

//TODO: Should we free temp objects here?
// What are temp objects? objects which does not have a valid id?
// Should we just wait until we make a gc?
PyObj* add_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:add_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue + b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue + b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue + b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result obj: %p\n", result);
    return result;
}

PyObj* sub_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:sub_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue - b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue - b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue - b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* mult_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:mult_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);

    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue * b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->intValue * b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue * b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* div_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:div_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);

    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / (float) b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (float) a->intValue / b->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = a->floatValue / (float) b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* floorDiv_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:floorDiv_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);

    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue / b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->floatValue / b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->intValue / b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = (int) (a->floatValue / b->intValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* mod_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:mod_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue % b->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->floatValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->intValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = fmod(a->floatValue, b->intValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* pow_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:pow_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        if (b->intValue < 0) {
            result->type = FLOAT;
            debugPrint("a value: %d, b value: %d\n", a->intValue, b->intValue);
            result->floatValue = pow(a->intValue, b->intValue);
            debugPrint("result value: %f\n", result->floatValue);
        }
        else {
            result->type = INT;
            result->intValue = pow(a->intValue, b->intValue);
            debugPrint("result value: %d\n", result->intValue);
        }
    }
    else if (a->type == FLOAT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = pow(a->floatValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if (a->type == INT && b->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = pow(a->intValue, b->floatValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    else if(a->type == FLOAT && b->type == INT) {
        result->type = FLOAT;
        result->floatValue = pow(a->floatValue, b->intValue);
        debugPrint("result value: %f\n", result->floatValue);
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* bitAnd_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:bitAnd_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue & b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* bitOr_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:bitOr_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue | b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* bitXor_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:bitXor_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue ^ b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* lshift_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:lshift_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue << b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* rshift_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:rshift_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (a->type == INT && b->type == INT) {
        result->type = INT;
        result->intValue = a->intValue >> b->intValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Both arguments must be integers.\n");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* neg_pyObj(PyObj* obj) {
    debugPrint("runtime.c:neg_pyObj(obj: %p)\n", obj);
    debugPrint("obj type: %d\n", obj->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (obj->type == INT) {
        result->type = INT;
        result->intValue = -obj->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else if(obj->type == FLOAT) {
        result->type = FLOAT;
        result->floatValue = -obj->floatValue;
        debugPrint("result value: %f\n", result->floatValue);
    }
    else {
        printf("RUNTIME ERROR: Value must be a number.\n");
    }
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* invert_pyObj(PyObj* obj) {
    debugPrint("runtime.c:invert_pyObj(obj: %p)\n", obj);
    debugPrint("obj type: %d\n", obj->type);
    PyObj* result = malloc(sizeof(PyObj));
    if (obj->type == INT) {
        result->type = INT;
        result->intValue = ~obj->intValue;
        debugPrint("result value: %d\n", result->intValue);
    }
    else {
        printf("RUNTIME ERROR: Value must be an integer.\n");
    }
    debugPrint("result: %p\n", result);
    return result;
}

bool eq_pyObj(PyObj* a, PyObj* b) {
    switch (a->type) {
        case INT:
            return a->intValue == b->intValue;
        case FLOAT:
            return a->floatValue == b->floatValue;
        case BOOL:
            return a->boolValue == b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
            return false;
    }
}

bool lt_pyObj(PyObj* a, PyObj* b) {
    switch (a->type) {
        case INT:
            return a->intValue < b->intValue;
        case FLOAT:
            return a->floatValue < b->floatValue;
        case BOOL:
            return a->boolValue < b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
        return false;
    }
}

bool lte_pyObj(PyObj* a, PyObj* b) {
    switch (a->type) {
        case INT:
            return a->intValue <= b->intValue;
        case FLOAT:
            return a->floatValue <= b->floatValue;
        case BOOL:
            return a->boolValue <= b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
        return false;
    }
}

bool gt_pyObj(PyObj* a, PyObj* b) {
    switch (a->type) {
        case INT:
            return a->intValue > b->intValue;
        case FLOAT:
            return a->floatValue > b->floatValue;
        case BOOL:
            return a->boolValue > b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
        return false;
    }
}

bool gte_pyObj(PyObj* a, PyObj* b) {
    switch (a->type) {
        case INT:
            return a->intValue >= b->intValue;
        case FLOAT:
            return a->floatValue >= b->floatValue;
        case BOOL:
            return a->boolValue >= b->boolValue;
        default:
            printf("RUNTIME ERROR: Not yet implemented!\n");
        return false;
    }
}

uint64_t cmp_pyObj(enum Comparison cmp, PyObj* a, PyObj* b) {
    switch (cmp) {
        case EQ:
            return eq_pyObj(a, b);
        case NOT_EQ:
            return !eq_pyObj(a, b);
        case LT:
            return lt_pyObj(a, b);
        case LTE:
            return lte_pyObj(a, b);
        case GT:
            return gt_pyObj(a, b);
        case GTE:
            return gte_pyObj(a, b);
        default:
            printf("RUNTIME ERROR: Invalid Comparison value!\n");
            return false;
    }
}

uint64_t unbox(PyObj* obj) {
    debugPrint("runtime.c:unbox(obj: %p)\n", obj);
    debugPrint("obj type: %d\n", obj->type);
    return obj->rawBits;
}

//TODO: Should there be a different int cast that truncates floats for example?
int intCast(PyObj* obj) {
    if(obj->type == BOOL) {
        return obj->boolValue ? 1 : 0;
    }
    if(obj->type == INT) {
        return obj->intValue;
    }
    printf("RUNTIME ERROR: Value can not be interpreted as an integer!\n");
    panic();
}

uint64_t boolCast(PyObj* obj) {
    if (obj->type == FLOAT) {
        //NOTE: -0.0 is considered false, but it has the sign bit set, so rawBits != 0 would fail
        return obj->floatValue != 0.0;
    }
    return obj->rawBits;
}

PyObj* createCopy(PyObj* obj) {
    debugPrint("runtime.c:createCopy(obj: %p)\n", obj);
    PyObj* copy = malloc(sizeof(PyObj));
    copy->type = obj->type;
    copy->rawBits = obj->rawBits;
    return copy;
}

PyObj* not_pyObj(PyObj* obj) {
    debugPrint("runtime.c:not_pyObj(obj: %p)\n", obj);
    debugPrint("obj type: %d\n", obj->type);
    PyObj* result = malloc(sizeof(PyObj));
    result->type = BOOL;
    result->boolValue = !boolCast(obj);
    debugPrint("result: %p\n", result);
    return result;
}

PyObj* and_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:and_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    //TODO: Do we have to copy? Because pyObjects are actually variables??
    // x = a and b would make x and a point to the same pyObj?
    // That might not be a problem with primitives?
    return boolCast(a) ? createCopy(b) : createCopy(a);
}

PyObj* or_pyObj(PyObj* a, PyObj* b) {
    debugPrint("runtime.c:and_pyObj(a: %p, b: %p)\n", a, b);
    debugPrint("a type: %d, b: type: %d\n", a->type, b->type);
    return boolCast(a) ? createCopy(a) : createCopy(b);
}

PyObj* boxInt(int value) {
    debugPrint("runtime.c:boxInt(value: %d)\n", value);
    PyObj* result = malloc(sizeof(PyObj));
    result->type = INT;
    result->intValue = value;
    return result;
}

PyObj* boxFloat(double value) {
    debugPrint("runtime.c:boxFloat(value: %f)\n", value);
    PyObj* result = malloc(sizeof(PyObj));
    result->type = FLOAT;
    result->floatValue = value;
    return result;
}

PyObj* boxBool(bool value) {
    debugPrint("runtime.c:boxBool(value: %d)\n", value);
    PyObj* result = malloc(sizeof(PyObj));
    result->type = BOOL;
    result->boolValue = value;
    return result;
}

PyObj* boxString(char* value) {
    debugPrint("runtime.c:boxString(value: %s)\n", value);
    PyObj* result = malloc(sizeof(PyObj));
    result->type = STRING;
    result->strValue = value;
    return result;
}

PyObj* createPyObj(int id) {
    debugPrint("runtime.c:createPyObj(id: %d)\n", id);
    PyObj* result = malloc(sizeof(PyObj));
    insert(objectMap, id, result);
    return result;
}

PyObj* setPyObj_int(int id, int value) {
    debugPrint("runtime.c:setPyObj_int(id: %d, value: %d)\n", id, value);
    PyObj* obj = get(objectMap, id);
    if (obj == NULL) {
        obj = createPyObj(id);
    }
    obj->intValue = value;
    obj->type = INT;
    debugPrint("result: %p\n", obj);
    return obj;
}

PyObj* setPyObj_float(int id, double value) {
    debugPrint("runtime.c:setPyObj_float(id: %d, value: %f)\n", id, value);
    PyObj* obj = get(objectMap, id);
    if (obj == NULL) {
        obj = createPyObj(id);
    }
    obj->floatValue = value;
    obj->type = FLOAT;
    debugPrint("result: %p\n", obj);
    return obj;
}

PyObj* setPyObj_bool(int id, bool value) {
    debugPrint("runtime.c:setPyObj_bool(id: %d, value: %d)\n", id, value);
    PyObj* obj = get(objectMap, id);
    if (obj == NULL) {
        obj = createPyObj(id);
    }
    else {
        // Clearing, because setting boolValue only sets the lowest 1 byte
        obj->rawBits = 0;
    }
    obj->boolValue = value;
    obj->type = BOOL;
    debugPrint("result: %p\n", obj);
    return obj;
}

PyObj* setPyObj_str(int id, char* value) {
    debugPrint("runtime.c:setPyObj_str(id: %d, value: %s)\n", id, value);
    PyObj* obj = get(objectMap, id);
    if (obj == NULL) {
        obj = createPyObj(id);
    }
    obj->strValue = value;
    obj->type = STRING;
    debugPrint("result: %p\n", obj);
    return obj;
}

void storePyObj(int id, PyObj* obj) {
    debugPrint("runtime.c:storePyObj(obj: %p, id: %d)\n", obj, id);
    insert(objectMap, id, obj);
}

void printPyObj(PyObj* obj) {
    debugPrint("runtime.c:printPyObj(obj: %p)\n", obj);
    switch (obj->type) {
        case INT:
            printf("%d\n", obj->intValue);
            break;
        case FLOAT:
            printf("%f\n", obj->floatValue);
            break;
        case BOOL:
            if (obj->boolValue) {
                printf("True\n");
            }
            else {
                printf("False\n");
            }
            break;
        case STRING:
            printf("%s\n", obj->strValue);
            break;
        default:
            printf("Unknown type: %d\n", obj->type);
    }
}