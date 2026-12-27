#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "object.h"
#include "runtime.h"
#include "comparison.h"
#include "extern.h"
#include "float.h"
#include "int.h"
#include "method.h"
#include "range.h"
#include "set.h"
#include "string.h"
#include "util.h"

PyType* objType;

void obj_initType() {
    type_initFor(objType, "object", 0);
    objType->_new = obj_new;
    objType->getattr = obj_getAttributeOrNull;
    objType->setattr = obj_setAttribute;
    objType->str = obj_str;
    objType->repr = obj_repr;
}

PyObject* obj_new(PyType* type) {
    debugPrint("obj_new()\n");
    PyObject* result = calloc(1, sizeof(PyObject));
    result->typeTag = OBJECT;
    // result->type = objType;
    result->type = type;
    if (type->hasDict) result->dict = dict_create(0);
    debugPrint("result: %p\n", result);
    return result;
}

void obj_setAttribute(PyObject* self, PyObject* attr, PyObject* value) {
    debugPrint("obj_setAttribute(self: %p, attr: %p, value: %p)\n", self, attr, value);
    if (self->dict == NULL) {
        error_fmt("'%s' object has no __dict__ for setting attributes", self->type->name);
    }
    dict_setItem(self->dict, attr, value);
}

PyObject* obj_getAttribute(PyObject* self, PyObject* attr) {
    debugPrint("obj_getAttribute(self: %p, attr: %p)\n", self, attr);
    PyObject* result = obj_getAttributeOrNull(self, attr);
    if (result != NULL) return result;
    error("attribute not found.");
}

PyObject* obj_getAttributeOrNull(PyObject* self, PyObject* attr) {
    debugPrint("obj_getAttributeOrNull(self: %p, attr: %p)\n", self, attr);
    if (self->dict != NULL) {
        //TODO: Special attribute handling is done through descriptors, not key comparisons
        if (pyObject_eq(attr, (PyObject*) str_create("__dict__"))) {
            return (PyObject*) self->dict;
        }
        PyObject* value = dict_getItem(self->dict, attr, false);
        if (value != NULL) return value;
    }
    return bindAttribute(type_getAttributeOrNull(self->type, attr), self);
}

//TODO: Maybe rename this file to "dispatch"? Create a NEW "dispath.c" file, there should be an object file too.
//And also the functions, eg.: dispatch_add, dispatch_eq?

PyObject* pyObject_add(PyObject* a, PyObject* b) {
    if (a->type->add != NULL) {
        PyObject* result = a->type->add(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->add != NULL) {
        PyObject* result = b->type->add(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support (__add__, __radd__)

    PyString* addStr = str_create("__add__");
    PyObject* addFunc = type_getAttributeOrNull(a->type, addStr);
    if (addFunc != NULL) {
        return callPyObject(addFunc, list_create(2, a, b), dict_create(0));
    }

    error_fmt("addition is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_sub(PyObject* a, PyObject* b) {
    if (a->type->sub != NULL) {
        PyObject* result = a->type->sub(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->sub != NULL) {
        PyObject* result = b->type->sub(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support (__sub__, __rsub__)

    error_fmt("subtraction is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_mult(PyObject* a, PyObject* b) {
    if (a->type->mult != NULL) {
        PyObject* result = a->type->mult(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->mult != NULL) {
        PyObject* result = b->type->mult(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support (__mult__, __rmult__)

    error_fmt("multiplication is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_div(PyObject* a, PyObject* b) {
    if (a->type->div != NULL) {
        PyObject* result = a->type->div(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->div != NULL) {
        PyObject* result = b->type->div(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support (__div__, __rdiv__)

    error_fmt("division is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_floorDiv(PyObject* a, PyObject* b) {
    if (a->type->floorDiv != NULL) {
        PyObject* result = a->type->floorDiv(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->floorDiv != NULL) {
        PyObject* result = b->type->floorDiv(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("floor division is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_mod(PyObject* a, PyObject* b) {
    if (a->type->mod != NULL) {
        PyObject* result = a->type->mod(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->mod != NULL) {
        PyObject* result = b->type->mod(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("modulo is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_pow(PyObject* a, PyObject* b) {
    if (a->type->pow != NULL) {
        PyObject* result = a->type->pow(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->pow != NULL) {
        PyObject* result = b->type->pow(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("power is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_bitAnd(PyObject* a, PyObject* b) {
    if (a->type->bitAnd != NULL) {
        PyObject* result = a->type->bitAnd(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->bitAnd != NULL) {
        PyObject* result = b->type->bitAnd(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("bitwise and is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_bitOr(PyObject* a, PyObject* b) {
    if (a->type->bitOr != NULL) {
        PyObject* result = a->type->bitOr(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->bitOr != NULL) {
        PyObject* result = b->type->bitOr(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("bitwise or is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_bitXor(PyObject* a, PyObject* b) {
    if (a->type->bitXor != NULL) {
        PyObject* result = a->type->bitXor(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->bitXor != NULL) {
        PyObject* result = b->type->bitXor(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("bitwise xor is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_lshift(PyObject* a, PyObject* b) {
    if (a->type->lshift != NULL) {
        PyObject* result = a->type->lshift(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->lshift != NULL) {
        PyObject* result = b->type->lshift(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("bitwise left shift is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_rshift(PyObject* a, PyObject* b) {
    if (a->type->rshift != NULL) {
        PyObject* result = a->type->rshift(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }
    if (b->type->rshift != NULL) {
        PyObject* result = b->type->rshift(a, b);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("bitwise right shift is not defined for '%s' and '%s'", a->type->name, b->type->name);
}

PyObject* pyObject_neg(PyObject* obj) {
    if (obj->type->neg != NULL) {
        PyObject* result = obj->type->neg(obj);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("negation is not defined for '%s'", obj->type->name);
}

PyObject* pyObject_invert(PyObject* obj) {
    if (obj->type->invert != NULL) {
        PyObject* result = obj->type->invert(obj);
        if (result != NOT_IMPLEMENTED) return result;
    }

    //TODO: Dunder support

    error_fmt("inversion is not defined for '%s'", obj->type->name);
}

PyObject* pyObject_not(PyObject* obj) {
    return pyObject_convertToBool(obj) ? falseObject : trueObject;
}

//TODO: Should there be a different int cast that truncates floats for example?
//TODO: How to name? is it cast or coerce? or just convert?
//TODO: This should be convertToInt? Or just pyObject_toInt?
//TODO: Move to int.c
//TODO: "convert" is VERY misleading here.
int64_t pyObject_convertToInt(PyObject* obj) {
    debugPrint("pyObject_convertToInt(obj: %p)\n", obj);
    switch (obj->typeTag) {
        case BOOL:
            return ((PyBool*)obj)->value ? 1 : 0;
        case INT:
            return ((PyInt*)obj)->value;
        default:
            error_fmt("Type %d can not be interpreted as an integer!", obj->typeTag);
    }
}

//TODO: Move to float.c
double pyObject_convertToFloat(PyObject* obj) {
    switch (obj->typeTag) {
        case BOOL:
            return ((PyBool*)obj)->value ? 1 : 0;
        case INT:
            return ((PyInt*)obj)->value;
        case FLOAT:
            return ((PyFloat*)obj)->value;
        default:
            printf("RUNTIME ERROR: Type %d can not be interpreted as a float!\n", obj->typeTag);
            panic();
    }
}

// TODO: Move to bool.c
PyObject* pyObject_convertToBoolObj(PyObject* obj) {
    return pyObject_convertToBool(obj) ? trueObject : falseObject;
}

//TODO: Move to bool.c
//TODO: Should this be a slot instead? actually yea this is __bool__ no? or something like that
uint64_t pyObject_convertToBool(PyObject* obj) {
    if (obj == NULL) return false;

    switch (obj->typeTag) {
        case NONE: return false;
        case BOOL: return ((PyBool*)obj)->value;
        case INT: return ((PyInt*)obj)->value != 0;
        case FLOAT:
            //NOTE: -0.0 is considered false, but it has the sign bit set, so rawBits != 0 would fail
            return ((PyFloat*)obj)->value != 0.0;
        case STRING:
            PyString* str = (PyString*)obj;
            return str->codePointLength;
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
            return set->count > 0;
        default:
            //TODO: Maybe return falseObject; instead?
            error_fmt("Type %d can not be interpreted as a boolean!", obj->typeTag);
    }
}

bool pyObject_eqNumeric(PyObject* a, PyObject* b) {
    if (b->typeTag != INT && b->typeTag != FLOAT && b->typeTag != BOOL)
        return false;

    if (a->typeTag == FLOAT || b->typeTag == FLOAT)
        return pyObject_convertToFloat(a) == pyObject_convertToFloat(b);

    return pyObject_convertToInt(a) == pyObject_convertToInt(b);
}

bool pyObject_eq(PyObject* a, PyObject* b) {
    if (a == b) return true;

    switch (a->typeTag) {
        case INT:
        case FLOAT:
        case BOOL:
            return pyObject_eqNumeric(a, b);
        case STRING:
            return b->typeTag == STRING && strcmp(((PyString*)a)->data, ((PyString*)b)->data) == 0;
        case RANGE:
            return b->typeTag == RANGE && range_equals((Range*) a, (Range*) b);
        case LIST:
            return b->typeTag == LIST && list_equals((PyList*) a, (PyList*) b);
        case DICT:
            return b->typeTag == DICT && dict_equals((PyDict*) a, (PyDict*) b);
        case SET:
            return b->typeTag == SET && set_equals((PySet*) a, (PySet*) b);
        case TUPLE:
            return b->typeTag == TUPLE && tuple_equals((PyTuple*) a, (PyTuple*) b);
        // NOTE: These types compare equal by identity only. If the early a == b fails, these can only be false at this point.
        case NONE:
        case TYPE:
            return false;
        default:
            error_fmt("equality between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
    }
}

bool pyObject_lt(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return ((PyInt*)a)->value < ((PyInt*)b)->value;
        case FLOAT:
            return ((PyFloat*)a)->value < ((PyFloat*)b)->value;
        case BOOL:
            return ((PyBool*)a)->value < ((PyBool*)b)->value;
        default:
            printf("RUNTIME ERROR: '<' comparison between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_lte(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return ((PyInt*)a)->value <= ((PyInt*)b)->value;
        case FLOAT:
            return ((PyFloat*)a)->value <= ((PyFloat*)b)->value;
        case BOOL:
            return ((PyBool*)a)->value <= ((PyBool*)b)->value;
        default:
            printf("RUNTIME ERROR: '<=' comparison between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_gt(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return ((PyInt*)a)->value > ((PyInt*)b)->value;
        case FLOAT:
            return ((PyFloat*)a)->value > ((PyFloat*)b)->value;
        case BOOL:
            return ((PyBool*)a)->value > ((PyBool*)b)->value;
        default:
            printf("RUNTIME ERROR: '>' comparison between types %d and %d is not supported!\n", a->typeTag, b->typeTag);
            panic();
    }
}

bool pyObject_gte(PyObject* a, PyObject* b) {
    switch (a->typeTag) {
        case INT:
            return ((PyInt*)a)->value >= ((PyInt*)b)->value;
        case FLOAT:
            return ((PyFloat*)a)->value >= ((PyFloat*)b)->value;
        case BOOL:
            return ((PyBool*)a)->value >= ((PyBool*)b)->value;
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
            error("operand must be string, not yet implemented! Conversion?");
        }
        case RANGE:
            return range_contains((Range*) b, a);
        default:
            error_fmt("'in' operation with type %d is not supported!\n", b->typeTag);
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
            error_fmt("invalid comparison type: %d!", cmp);
    }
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
            return ((PyBool*)obj)->value ? 1 : 0;
        case INT: {
            int64_t value = ((PyInt*)obj)->value;
            //NOTE: hash(-1) == hash(-2)
            if (value == -1) return -2;
            return value;
        }
        case FLOAT: {
            double value = ((PyFloat*)obj)->value;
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

PyObject* obj_copy(PyObject* obj) {
    debugPrint("obj_copy(obj: %p)\n", obj);
    PyObject* result = obj_new(obj->type);
    result->type = obj->type;
    result->dict = dict_copy(obj->dict);
    return result;
}

PyString* obj_str(PyObject* obj) {
    return obj->type->repr(obj);
}

PyString* obj_repr(PyObject* obj) {
    return str_create(format_str("<%s object at %p>", obj->type->name, obj));
}