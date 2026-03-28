#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>
#include <stdint.h>

#include "linked_list.h"

#define DEBUG false
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

//NOTE: Keep in sync with C# enum!
enum Comparison
{
    EQ,
    NOT_EQ,
    LT,
    LTE,
    GT,
    GTE,
};

//NOTE: Keep in sync with C# enum!
enum PyType {
    NONE,
    INT,
    FLOAT,
    BOOL,
    STRING
};

//TODO: Maybe rename to PyLiteral or PyPrimitive?
// I think this will only be used to just hold primitives. Or ptrs as well?
// It will probably hold pointers as well, not really just a primitive container
typedef struct PyObj {
    enum PyType type;
    // The union means all these fields share the same 8 bytes of memory!
    union {
        int intValue;
        double floatValue;
        bool boolValue;
        char* strValue;
        uint64_t rawBits; // Overlay to read the raw bits
    };
} PyObj;


//TODO: Would this structure be better?
// typedef struct PyIntObject {
//     PyObject base;
//     int value;
// } PyIntObject;
//
// typedef struct PyFloatObject {
//     PyObject base;
//     float value;
// } PyFloatObject;

void startRuntime();
void stopRuntime();

//TODO: Maybe rename back to pyObj_add
PyObj* add_pyObj(PyObj* a, PyObj* b);
PyObj* sub_pyObj(PyObj* a, PyObj* b);
PyObj* mult_pyObj(PyObj* a, PyObj* b);
PyObj* div_pyObj(PyObj* a, PyObj* b);
PyObj* floorDiv_pyObj(PyObj* a, PyObj* b);
PyObj* mod_pyObj(PyObj* a, PyObj* b);
PyObj* pow_pyObj(PyObj* a, PyObj* b);
PyObj* bitAnd_pyObj(PyObj* a, PyObj* b);
PyObj* bitOr_pyObj(PyObj* a, PyObj* b);
PyObj* bitXor_pyObj(PyObj* a, PyObj* b);
PyObj* lshift_pyObj(PyObj* a, PyObj* b);
PyObj* rshift_pyObj(PyObj* a, PyObj* b);

PyObj* neg_pyObj(PyObj* obj);
PyObj* invert_pyObj(PyObj* obj);
PyObj* not_pyObj(PyObj* obj);
PyObj* and_pyObj(PyObj* a, PyObj* b);
PyObj* or_pyObj(PyObj* a, PyObj* b);

uint64_t cmp_pyObj(enum Comparison cmp, PyObj* a, PyObj* b);

PyObj* boxInt(int value);
PyObj* boxFloat(double value);
PyObj* boxBool(bool value);
PyObj* boxString(char* value);
uint64_t unbox(PyObj* obj);
uint64_t boolCast(PyObj* obj);

PyObj* createPyObj(int id);
PyObj* setPyObj_int(int id, int value);
PyObj* setPyObj_float(int id, double value);
PyObj* setPyObj_bool(int id, bool value);
PyObj* setPyObj_str(int id, char* value);

void storePyObj(PyObj* obj, int id);
void printPyObj(PyObj* obj);


// List* createList(char* name);
//
// void appendListItem_int(char* listName, int value);
// void appendListItem_float(char* listName, float value);
// void appendListItem_bool(char* listName, int value);
//
// void setListItem_int(char* listName, int value, int index);
// void setListItem_float(char* listName, float value, int index);
// void setListItem_bool(char* listName, int value, int index);
//
// int getListItem_int(char* listName, int index);
// float getListItem_float(char* listName, int index);
// int getListItem_bool(char* listName, int index);
// void* getListItem_unknown(char* listName, int index);
//
// void setListItemType(char* listName, int index, int pyType);
// int getListItemType(char* listName, int index);
//
// void printList(char* listName);

#endif //RUNTIME_H
