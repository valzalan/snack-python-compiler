#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "strings.h"
#include "extern.h"
#include "function.h"
#include "iterator.h"
#include "object.h"
#include "runtime.h"
#include "slice.h"
#include "util.h"

// str type docs:
// https://docs.python.org/3/library/stdtypes.html#textseq

// Common string operations:
// https://docs.python.org/3/library/string.html

PyString* str_create_len(char* data, int byteLength) {
    debugPrint("str_create_len(data: %p, byteLength: %d)\n", data, byteLength);

    PyString* str = malloc(sizeof(PyString));
    str->base.base.type = STRING;
    str->base.next = str_next;
    str->byteLength = byteLength;
    str->codePointLength = utf8_count(data, byteLength);
    str->data = data;
    return str;
}

PyString* str_create(char* data) {
    debugPrint("str_create(data: %p)\n", data);
    return str_create_len(data, strlen(data));
}

Class* str_initClass() {
    Class* cls = class_create("str", 0);
    registerMethod(cls, "join", str_join);
    return cls;
}

PyString* str_concat(PyObject* a, PyObject* b) {
    debugPrint("str_concat(a: %p, b: %p)\n", a, b);

    if (a->type != STRING || b->type != STRING) {
        printf("RUNTIME ERROR: String concatenation requires both types to be strings!\n");
        panic();
    }

    PyString* strA = (PyString*) a;
    PyString* strB = (PyString*) b;

    int byteLength = strA->byteLength + strB->byteLength;
    char* result = malloc(sizeof(char) * (byteLength + 1));
    memcpy(result, strA->data, strA->byteLength);
    memcpy(result + strA->byteLength, strB->data, strB->byteLength);
    result[byteLength] = '\0';

    return str_create_len(result, byteLength);
}

PyString* str_multiply(PyString* str, int n) {
    debugPrint("str_multiply(str: %p, n: %d)\n", str, n);

    if (n < 0) n = 0;
    int byteLength = str->byteLength * n;

    char* result = malloc(sizeof(char) * (byteLength + 1));
    for (int i = 0; i < n; i++) {
        memcpy(result + i * str->byteLength, str->data, str->byteLength);
    }
    result[byteLength] = '\0';

    return str_create_len(result, byteLength);
}

PyString* str_charAt(PyString* str, int index) {
    debugPrint("str_charAt(str: %p, index: %d)\n", str, index);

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

PyString* str_charAt_obj(PyString* str, PyObject* indexObj) {
    debugPrint("str_charAt_obj(str: %p, indexObj: %p)\n", str, indexObj);
    int index = convertToIndex(indexObj, str->codePointLength, false);
    return str_charAt(str, index);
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

PyObject* str_next(Iterator* iterator) {
    debugPrint("str_next(iterator: %p)\n", iterator);
    PyString* str = (PyString*) iterator->iterable;

    if (iterator->location < str->codePointLength) {
        return (PyObject*) str_charAt(str, iterator->location++);
    }

    return NULL;
}

PyString* str_join(PyString* self, Iterable* iterable) {
    debugPrint("str_join(iterable: %p)\n", iterable);

    PyList* parts = list_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);

    int dataLength = 0;
    while (item != NULL) {
        if (item->type != STRING) {
            printf("TYPE ERROR: str.join() requires all items to be strings!\n");
            panic();
        }
        dataLength += ((PyString*) item)->byteLength;
        list_append(parts, item);
        item = iterator_next(iterator);
    }

    int separators = parts->size > 0 ? parts->size - 1 : 0;
    int byteLength = dataLength + separators * self->byteLength;

    char* result = malloc(sizeof(char) * (byteLength + 1));
    int offset = 0;
    for (int i = 0; i < parts->size; i++) {
        if (i > 0) {
            memcpy(result + offset, self->data, self->byteLength);
            offset += self->byteLength;
        }
        PyString* part = (PyString*) parts->head[i];
        memcpy(result + offset, part->data, part->byteLength);
        offset += part->byteLength;
    }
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