#ifndef RUNTIME_H
#define RUNTIME_H
#include <stdbool.h>
#include <stdint.h>
#include "pyObj.h"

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
int intCast(PyObj* obj);

PyObj* createPyObj(int id);
PyObj* setPyObj_int(int id, int value);
PyObj* setPyObj_float(int id, double value);
PyObj* setPyObj_bool(int id, bool value);
PyObj* setPyObj_str(int id, char* value);

void storePyObj(int id, PyObj* obj);
void printPyObj(PyObj* obj);

#endif //RUNTIME_H
