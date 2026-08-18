#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "strings.h"
#include "extern.h"
#include "object.h"
#include "runtime.h"
#include "slice.h"
#include "util.h"

PyString* str_create_len(char* data, int byteLength) {
    PyString* str = malloc(sizeof(PyString));
    str->base.base.type = STRING;
    str->base.next = NULL;
    str->byteLength = byteLength;
    str->codePointLength = utf8_count(data, byteLength);
    str->data = data;
    return str;
}

PyString* str_create(char* data) {
    return str_create_len(data, strlen(data));
}

PyString* str_concat(PyObject* a, PyObject* b) {
    if (a->type != STRING || b->type != STRING) {
        printf("RUNTIME ERROR: String concatenation requires both types to be strings!");
        panic();
    }
    PyString* result = malloc(sizeof(PyObject));
    // result->type = STRING;
    // result->stringValue = malloc(strlen(a->stringValue) + strlen(b->stringValue) + 1);
    // strcpy(result->stringValue, a->stringValue);
    // strcat(result->stringValue, b->stringValue);
    return result;
}

PyString* str_multiply(PyString* a, int n) {
    PyString* result = malloc(sizeof(PyString));
    // result->type = STRING;
    // result->stringValue = malloc(strlen(a->stringValue) * n + 1);
    // for (int i = 0; i < n; i++) {
        // strcat(result->stringValue, a->stringValue);
    // }
    return result;
}

PyString* str_charAt(PyString* str, PyObject* indexObj) {
    int index = convertToIndex(indexObj, str->codePointLength, false);

    // Walk to the byte offset where the index-th code point starts.
    int offset = 0;
    for (int i = 0; i < index; i++) {
        offset += utf8_width(str->data[offset]);
    }

    int width = utf8_width(str->data[offset]);

    char* charStr = malloc(width + 1);
    memcpy(charStr, str->data + offset, width);
    charStr[width] = '\0';

    return str_create_len(charStr, width);
}

PyString* str_slice(PyString* str, PySlice* slice) {
    debugPrint("str_slice(str: %p, slice: %p)\n", str, slice);

    Slice normal;
    slice_normalize(&normal, str->codePointLength, slice);

    int cpLen = str->codePointLength;
    int offsets[cpLen + 1];
    int off = 0;
    for (int k = 0; k < cpLen; k++) {
        offsets[k] = off;
        off += utf8_width(str->data[off]);
    }
    offsets[cpLen] = str->byteLength;

    char buffer[str->byteLength + 1];

    int byteLength = 0;
    if (normal.step < 0) {
        for (int i = normal.start; i > normal.stop; i += normal.step) {
            int width = offsets[i + 1] - offsets[i];
            memcpy(buffer + byteLength, str->data + offsets[i], width);
            byteLength += width;
        }
    }
    else {
        for (int i = normal.start; i < normal.stop; i += normal.step) {
            int width = offsets[i + 1] - offsets[i];
            memcpy(buffer + byteLength, str->data + offsets[i], width);
            byteLength += width;
        }
    }

    char* result = malloc(sizeof(char) * byteLength + 1);
    memcpy(result, buffer, byteLength);
    result[byteLength] = '\0';
    return str_create_len(result, byteLength);
}

void str_print(PyString* str, bool quote) {
    if (quote) putchar('\'');
    fwrite(str->data, 1, str->byteLength, stdout);
    if (quote) putchar('\'');
}

int utf8_width(unsigned char lead) {
    if (lead < 0x80) return 1;
    if (lead < 0xE0) return 2;
    if (lead < 0xF0) return 3;
    return 4;
}

int utf8_count(char* str, int byteLength) {
    int n = 0;
    int i = 0;
    while (i < byteLength) {
        i += utf8_width(str[i]);
        n++;
    }
    return n;
}