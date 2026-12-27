#ifndef STRINGS_H
#define STRINGS_H
#include "iterable.h"
#include "list.h"
#include "object.h"
#include "slice.h"

typedef struct PyType PyType;

extern PyType* strType;

typedef struct PyString {
    Iterable base;
    int byteLength;
    int codePointLength;
    char* data;
} PyString;

void str_initType();
PyString* str_create_len(char* data, int byteLength);
PyString* str_create(char* data);
PyObject* str_new(PyType* type);
PyObject* str_init(PyObject* str, PyList* args, PyDict* kwargs);
PyObject* str_concat(PyObject* a, PyObject* b);
PyObject* str_multiply(PyObject* a, PyObject* b);
PyString* str_charAt(PyString* str, int index);
PyString* str_charAt_obj(PyString* str, PyObject* indexObj);
PyString* str_slice(PyString* str, PySlice* slice);
PyObject* str_next(Iterator* iterator);
PyString* str_join(PyString* self, Iterable* iterable);
PyList* str_split(PyString* self, PyObject* sep, PyObject* maxSplit);
PyObject* str_isSpace(PyString* self);
PyString* str_strip(PyString* self, PyObject* chars);
PyString* str_replace(PyString* self, PyObject* old, PyObject* new, PyObject* count);
PyObject* str_startsWith(PyString* self, PyObject* prefix, PyObject* start, PyObject* end);
bool str_containsCodePoint(PyString* str, int codePoint);
bool str_containsSubstr(PyString* str, PyString* substr);
//TODO: Could do explicit type variants as well maybe:
// int str_find(PyString* self, Slice* slice);
void str_print(PyString* str, bool quote);
PyString* str_str(PyObject* obj);
PyString* str_repr(PyObject* obj);
void str_appendStr(PyString* strObj, char* str);
int utf8_width(unsigned char lead);
int utf8_count(char* str, int byteLength);
unsigned int utf8_decode(const unsigned char* str, int* width);
int codePointIndexToByteOffset(PyString* str, int cpIndex);
bool isWhitespaceCodePoint(unsigned int cp);
int whitespaceWidthAt(const unsigned char* data, int i);

#endif //STRINGS_H