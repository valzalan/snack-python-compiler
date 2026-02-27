#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>

#include "linked_list.h"

#define DEBUG false
#define debugPrint(...) if(DEBUG) printf(__VA_ARGS__);

enum PyType {
    INT,    // 0
    FLOAT,  // 1
    BOOL,   // 2
    STRING  // 3
};

struct PyObject {
    enum PyType type;
    void* value;
};

// struct PyTypeObject {
//     const char* name;
//     MethodTable* methods;
//     AttributeDict* dict;
// };

void startRuntime();
void stopRuntime();

// struct PyObject* PyObject_GetIter(struct PyObject* obj);
// struct PyObject* PyIter_Next(struct PyObject* iter);

List* createList(char* name);

void appendListItem_int(char* listName, int value);
void appendListItem_float(char* listName, float value);
void appendListItem_bool(char* listName, int value);

void setListItem_int(char* listName, int value, int index);
void setListItem_float(char* listName, float value, int index);
void setListItem_bool(char* listName, int value, int index);

int getListItem_int(char* listName, int index);
float getListItem_float(char* listName, int index);
int getListItem_bool(char* listName, int index);
void* getListItem_unknown(char* listName, int index);

void setListItemType(char* listName, int index, int pyType);
int getListItemType(char* listName, int index);

void printList(char* listName);

//TODO:
// struct Iterable {
//
// };
//
// void* iter_next(struct Iterable* iter) {
//
// }

// _it = iter(obj)          # calls obj.__iter__()
// while True:
//     try:
//         x = next(_it)    # calls _it.__next__()
//     except StopIteration:
//         break


// The object must implement the iteration protocol:
//
// Either __iter__() returning an iterator
//
// Or __getitem__(index) starting at index 0 (legacy fallback)

#endif //RUNTIME_H
