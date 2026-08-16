#include "strings.h"

#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#include "extern.h"
#include "object.h"
#include "runtime.h"
#include "util.h"

PyObject* str_concat(PyObject* a, PyObject* b) {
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

PyObject* str_multiply(PyObject* a, int n) {
    PyObject* result = malloc(sizeof(PyObject));
    result->type = STRING;
    result->stringValue = malloc(strlen(a->stringValue) * n + 1);
    for (int i = 0; i < n; i++) {
        strcat(result->stringValue, a->stringValue);
    }
    return result;
}

PyObject* str_charAt(PyObject* strObj, PyObject* indexObj) {
    int index = convertToIndex(indexObj, strlen(strObj->stringValue), false);
    char* charStr = malloc(sizeof(char) * 2);
    charStr[0] = strObj->stringValue[index];
    charStr[1] = '\0';
    return pyObject_create_string(charStr);
}

PyObject* str_slice(PyObject* str, PyObject* start, PyObject* end, PyObject* step) {
    debugPrint("str_slice(str: %p, start: %p, end: %p, step: %p)\n", str, start, end, step);

    Slice slice;
    normalizeSlice(&slice, strlen(str->stringValue), start, end, step);

    int resultSize = (max(slice.start, slice.end) - min(slice.start, slice.end)) % slice.step;
    char* resultStr = malloc(sizeof(char) * (resultSize + 1));

    int j = 0;
    if (slice.step < 0) {
        for(int i = slice.start; i > slice.end; i += slice.step) {
            resultStr[j++] = str->stringValue[i];
        }
    }
    else {
        for(int i = slice.start; i < slice.end; i += slice.step) {
            resultStr[j++] = str->stringValue[i];
        }
    }

    resultStr[j] = '\0';
    return pyObject_create_string(resultStr);
}
