#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>

#include "linked_list.h"

#define DEBUG false
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

enum PyType {
    NONE,
    INT,    // 0
    FLOAT,  // 1
    BOOL,   // 2
    STRING  // 3
};

//TODO: How do we make it into a "base" struct?
typedef struct PyObject {
    enum PyType type;
    int intValue;
    double floatValue;
    bool boolValue;
} PyObject;

//TODO: Try to do these:? Not priority rn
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
PyObject* add_pyObj(PyObject* a, PyObject* b);
PyObject* sub_pyObj(PyObject* a, PyObject* b);
PyObject* mult_pyObj(PyObject* a, PyObject* b);
PyObject* div_pyObj(PyObject* a, PyObject* b);
PyObject* floorDiv_pyObj(PyObject* a, PyObject* b);
PyObject* mod_pyObj(PyObject* a, PyObject* b);
PyObject* pow_pyObj(PyObject* a, PyObject* b);
PyObject* bitAnd_pyObj(PyObject* a, PyObject* b);
PyObject* bitOr_pyObj(PyObject* a, PyObject* b);
PyObject* bitXor_pyObj(PyObject* a, PyObject* b);
PyObject* lshift_pyObj(PyObject* a, PyObject* b);
PyObject* rshift_pyObj(PyObject* a, PyObject* b);

PyObject* neg_pyObj(PyObject* obj);
PyObject* invert_pyObj(PyObject* obj);
PyObject* not_pyObj(PyObject* obj);
PyObject* and_pyObj(PyObject* a, PyObject* b);
PyObject* or_pyObj(PyObject* a, PyObject* b);

PyObject* boxInt(int value);
PyObject* boxFloat(double value);
PyObject* boxBool(bool value);

PyObject* createPyObject(int id);
PyObject* setPyObject_int(int id, int value);
PyObject* setPyObject_float(int id, double value);
PyObject* setPyObject_bool(int id, bool value);

void storePyObject(PyObject* obj, int id);
void printPyObject(PyObject* obj);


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
