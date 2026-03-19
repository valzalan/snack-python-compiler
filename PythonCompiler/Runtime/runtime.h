#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>

#include "linked_list.h"

#define DEBUG true
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

enum PyType {
    INT,    // 0
    FLOAT,  // 1
    BOOL,   // 2
    STRING  // 3
};

//TODO: How do we make it into a "base" struct?
typedef struct PyObject {
    enum PyType type;
    int intValue;
    float floatValue;
    int boolValue;
    // void* ptrValue;
} PyObject;

void startRuntime();
void stopRuntime();

PyObject* add_pyObj(PyObject* a, PyObject* b);
PyObject* add_pyObj_int(PyObject* a, int b);
// void pyObj_add_float(PyObject* result, PyObject* a, float b);
PyObject* sub_pyObj(PyObject* a, PyObject* b);
PyObject* pyObj_mult(PyObject* a, PyObject* b);
PyObject* pyObj_div(PyObject* a, PyObject* b);
PyObject* pyObj_mod(PyObject* a, PyObject* b);

PyObject* createPyObject(int id);
PyObject* setPyObject_int(int id, int value);
PyObject* setPyObject_float(int id, float value);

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
