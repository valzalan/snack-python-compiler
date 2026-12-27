#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "string.h"
#include "extern.h"
#include "function.h"
#include "iterator.h"
#include "object.h"
#include "int.h"
#include "runtime.h"
#include "slice.h"
#include "util.h"

PyType* strType;

void str_initType() {
    type_initFor(strType, "str", 1, objType);
    strType->_new = str_new;
    strType->init = str_init;
    strType->str = str_str;
    strType->repr = str_repr;
    strType->add = str_concat;
    strType->mult = str_multiply;

    registerMethodWithParams(strType, "join", str_join, sig_method_posOnly1);

    Signature* splitSig = signature_create(list_create(2, noneObject, int_newFrom(-1)), 1, list_fromStrings(2, "sep", "maxsplit"), 0, 0, 0, 0);
    registerMethodWithParams(strType, "split", str_split, splitSig);

    registerMethod(strType, "isspace", str_isSpace);

    Signature* stripSig = signature_create(list_create(1, noneObject), 2, 0, 0, 0, 0, 0);
    registerMethodWithParams(strType, "strip", str_strip, stripSig);

    Signature* replaceSig = signature_create(list_create(1, int_newFrom(-1)), 3, list_fromStrings(1, "count"), 0, 0, 0, 0);
    registerMethodWithParams(strType, "replace", str_replace, replaceSig);

    Signature* startsWithSig = signature_create(list_create(2, noneObject, noneObject), 1, list_fromStrings(3, "prefix", "start", "end"), 0, 0, 0, 0);
    registerMethodWithParams(strType, "startswith", str_startsWith, startsWithSig);
}

// str type docs:
// https://docs.python.org/3/library/stdtypes.html#textseq

// Common string operations:
// https://docs.python.org/3/library/string.html

PyString* str_create_len(char* data, int byteLength) {
    debugPrint("str_create_len(data: %p, byteLength: %d)\n", data, byteLength);
    PyString* str = calloc(1, sizeof(PyString));
    str->base.base.typeTag = STRING;
    str->base.base.type = strType;
    str->base.next = str_next;
    str->byteLength = byteLength;
    str->codePointLength = utf8_count(data, byteLength);
    str->data = malloc(byteLength + 1);
    memcpy(str->data, data, byteLength);
    str->data[byteLength] = '\0';
    return str;
}

PyString* str_create(char* data) {
    debugPrint("str_create(data: %p)\n", data);
    return str_create_len(data, strlen(data));
}

PyObject* str_new(PyType* type) {
    debugPrint("str_new()\n");
    PyString* str = calloc(1, sizeof(PyString));
    str->base.base.typeTag = STRING;
    str->base.base.type = strType;
    str->base.next = str_next;
    debugPrint("result: %p\n", str);
    return str;
}

// class str(*, encoding='utf-8', errors='strict')
// class str(object)
// class str(object, encoding, errors='strict')
// class str(object, *, errors)
PyObject* str_init(PyObject* str, PyList* args, PyDict* kwargs) {
    debugPrint("str_init(str: %p, args: %p, kwargs: %p)\n", str, args, kwargs);
    if (args->size == 0) return str;

    PyObject* obj = args->head[0];
    if (obj->type->str != NULL) return obj->type->str(obj);
    if (obj->type->repr != NULL) return obj->type->repr(obj);
    return obj_str(obj);
}

PyObject* str_concat(PyObject* a, PyObject* b) {
    debugPrint("str_concat(a: %p, b: %p)\n", a, b);

    if (a->typeTag != STRING || b->typeTag != STRING) {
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

PyObject* str_multiply(PyObject* a, PyObject* b) {
    debugPrint("str_multiply(a: %p, b: %d)\n", a, b);
    PyString* str = a->type == strType ? a : b;
    int64_t n = pyObject_convertToInt(a->type == strType ? b : a);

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

bool str_containsSubstr(PyString* str, PyString* substr) {
    debugPrint("str_containsSubstr(str: %p, substr: %p)\n", str, substr);
    if (substr->byteLength == 0) {
        return true;
    }
    if (substr->byteLength > str->byteLength) {
        return false;
    }
    int last = str->byteLength - substr->byteLength;
    for (int i = 0; i <= last; i++) {
        if (str->data[i] == substr->data[0] && memcmp(str->data + i, substr->data, substr->byteLength) == 0) {
            return true;
        }
    }
    return false;
}

bool str_containsCodePoint(PyString* str, int codePoint) {
    debugPrint("str_containsCodePoint(str: %p, codePoint: %d)\n", str, codePoint);
    int i = 0;
    while (i < str->byteLength) {
        int width;
        unsigned int cp = utf8_decode((unsigned char*) str->data + i, &width);
        if ((unsigned int) codePoint == cp) {
            return true;
        }
        i += width;
    }
    return false;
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
        if (item->typeTag != STRING) {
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

PyList* str_splitWhitespace(PyString* str, int maxSplit) {
    debugPrint("str_splitWhitespace(str: %p, maxSplit: %d)\n", str, maxSplit);
    PyList* result = list_create(0);

    const int len = str->byteLength;
    const unsigned char* data = (const unsigned char*) str->data;

    int i = 0;
    int w;
    while (i < len && (w = whitespaceWidthAt(data, i)) > 0) i += w;

    while (i < len) {
        int start = i;

        if (maxSplit < 0 || result->size < maxSplit) {
            while (i < len && whitespaceWidthAt(data, i) == 0) i += utf8_width(data[i]);
        } else {
            i = len;
        }

        int partLen = i - start;
        char* partData = malloc(sizeof(char) * (partLen + 1));
        memcpy(partData, str->data + start, partLen);
        partData[partLen] = '\0';
        list_append(result, (PyObject*) str_create_len(partData, partLen));

        while (i < len && (w = whitespaceWidthAt(data, i)) > 0) i += w;
    }

    return result;
}

PyList* str_split(PyString* self, PyObject* sep, PyObject* maxSplit) {
    debugPrint("str_split(self: %p, sep: %p, maxSplit: %p)\n", self, sep, maxSplit);
    if (sep->typeTag != NONE && sep->typeTag != STRING) {
        error("'sep' argument must be a string");
    }
    if (maxSplit->typeTag != INT) {
        error("'maxSplit' argument must be an int");
    }

    int max = ((PyInt*)maxSplit)->value;
    if (sep->typeTag == NONE) return str_splitWhitespace(self, max);

    PyString* sepStr = (PyString*) sep;
    int splitCount = 0;

    PyList* result = list_create(0);

    int startOffset = 0;
    int i = 0;

    while (i <= self->byteLength - sepStr->byteLength && (max == -1 || splitCount < max)) {
        if (strncmp(self->data + i, sepStr->data, sepStr->byteLength) == 0) {
            int partLen = i - startOffset;
            char* partData = malloc(sizeof(char) * (partLen + 1));
            memcpy(partData, self->data + startOffset, partLen);
            partData[partLen] = '\0';
            list_append(result, (PyObject*) str_create_len(partData, partLen));
            splitCount++;
            i += sepStr->byteLength;
            startOffset = i;
        }
        else {
            i++;
        }
    }

    // Append the remainder
    int partLen = self->byteLength - startOffset;
    char* partData = malloc(sizeof(char) * (partLen + 1));
    memcpy(partData, self->data + startOffset, partLen);
    partData[partLen] = '\0';
    list_append(result, (PyObject*) str_create_len(partData, partLen));

    return result;
}

PyObject* str_isSpace(PyString* self) {
    debugPrint("str_isSpace(self: %p)\n", self);
    if (self->codePointLength == 0) {
        return falseObject;
    }

    int i = 0;
    while (i < self->byteLength) {
        int width;
        unsigned int cp = utf8_decode((const unsigned char*) self->data + i, &width);
        if (!isWhitespaceCodePoint(cp)) {
            return falseObject;
        }
        i += width;
    }

    return trueObject;
}

PyString* str_strip(PyString* self, PyObject* chars) {
    debugPrint("str_strip(self: %p, chars: %p)\n", self, chars);

    bool whiteSpace = chars->typeTag == NONE;
    if (chars->typeTag != STRING && chars->typeTag != NONE) {
        printf("'chars' argument must be a string\n");
        panic();
    }

    PyString* charsStr = (PyString*) chars;

    int startIndex = 0;
    int endByte = 0;
    bool foundStart = false;

    int i = 0;
    while (i < self->byteLength) {
        int width;
        unsigned int cp = utf8_decode((const unsigned char*) self->data + i, &width);
        bool keep = (whiteSpace && !isWhitespaceCodePoint(cp)) ||
                    (!whiteSpace && !str_containsCodePoint(charsStr, cp));
        if (keep) {
            if (!foundStart) {
                startIndex = i;
                foundStart = true;
            }
            endByte = i + width;
        }
        i += width;
    }

    int contentLen = foundStart ? (endByte - startIndex) : 0;
    char* result = malloc(sizeof(char) * (contentLen + 1));
    memcpy(result, self->data + startIndex, contentLen);
    result[contentLen] = '\0';
    return str_create_len(result, contentLen);
}

PyString* str_replace(PyString* self, PyObject* old, PyObject* new, PyObject* count) {
    debugPrint("str_strip(self: %p, old: %p, new: %p, count: %p)\n", self, old, new, count);
    if (old->typeTag != STRING || new->typeTag != STRING) {
        error("'old' and 'new' arguments must be strings");
    }
    if (count->typeTag != INT && count->typeTag != NONE) {
        error("'count' argument must be an int");
    }

    PyString* oldStr = (PyString*) old;
    PyString* newStr = (PyString*) new;
    int maxCount = count->typeTag == NONE ? -1 : ((PyInt*)count)->value;

    if (oldStr->byteLength == 0) {
        int points = self->codePointLength + 1;
        if (maxCount >= 0 && maxCount < points) points = maxCount;

        int byteLength = self->byteLength + points * newStr->byteLength;
        char* result = malloc(sizeof(char) * (byteLength + 1));

        int r = 0, inserted = 0, i = 0;
        while (i < self->byteLength) {
            if (inserted < points) {
                memcpy(result + r, newStr->data, newStr->byteLength);
                r += newStr->byteLength;
                inserted++;
            }
            int w = utf8_width(self->data[i]);
            memcpy(result + r, self->data + i, w);
            r += w;
            i += w;
        }
        if (inserted < points) {
            memcpy(result + r, newStr->data, newStr->byteLength);
        }
        result[byteLength] = '\0';
        return str_create_len(result, byteLength);
    }

    int occurrences = 0;
    int i = 0;
    while (i <= self->byteLength - oldStr->byteLength) {
        if (maxCount >= 0 && occurrences >= maxCount) break;
        if (memcmp(self->data + i, oldStr->data, oldStr->byteLength) == 0) {
            occurrences++;
            i += oldStr->byteLength;
        } else {
            i++;
        }
    }

    if (occurrences == 0) {
        char* result = malloc(sizeof(char) * (self->byteLength + 1));
        memcpy(result, self->data, self->byteLength);
        result[self->byteLength] = '\0';
        return str_create_len(result, self->byteLength);
    }

    int byteLength = self->byteLength + occurrences * (newStr->byteLength - oldStr->byteLength);
    char* result = malloc(sizeof(char) * (byteLength + 1));

    int r = 0, done = 0;
    i = 0;
    while (i < self->byteLength) {
        if (done < occurrences &&
            i <= self->byteLength - oldStr->byteLength &&
            memcmp(self->data + i, oldStr->data, oldStr->byteLength) == 0) {
            memcpy(result + r, newStr->data, newStr->byteLength);
            r += newStr->byteLength;
            i += oldStr->byteLength;
            done++;
        } else {
            result[r++] = self->data[i++];
        }
    }
    result[byteLength] = '\0';
    return str_create_len(result, byteLength);
}

PyObject* str_startsWith(PyString* self, PyObject* prefix, PyObject* start, PyObject* end) {
    debugPrint("str_startsWith(self: %p, prefix: %p, start: %p, end: %p)\n", self, prefix, start, end);
    if (prefix->typeTag != STRING && prefix->typeTag != TUPLE) {
        printf("'prefix' argument must be a string or tuple\n");
        panic();
    }

    // if (start == NULL) start = noneObject;
    // if (end == NULL) end = noneObject;

    if (start->typeTag != NONE && start->typeTag != INT) {
        printf("'start' argument must be an int\n");
        panic();
    }
    if (end->typeTag != NONE && end->typeTag != INT) {
        printf("'end' argument must be an int\n");
        panic();
    }

    PyTuple* prefixTuple = (PyTuple*) prefix;
    int count = prefix->typeTag == STRING ? 1 : prefixTuple->size;

    int startIndex = start->typeTag == NONE ? 0 : ((PyInt*)start)->value;
    int endIndex = end->typeTag == NONE ? self->codePointLength : ((PyInt*)end)->value;

    int startByte = codePointIndexToByteOffset(self, startIndex);
    int endByte = codePointIndexToByteOffset(self, endIndex);
    if (endByte < startByte) endByte = startByte;
    int len = endByte - startByte;

    bool found = false;
    for (int i = 0; i < count && !found; i++) {
        PyString* prefixStr = prefix->typeTag == STRING ? (PyString*) prefix : (PyString*) prefixTuple->head[i];
        if (prefixStr->byteLength > len) continue;
        if (memcmp(self->data + startByte, prefixStr->data, prefixStr->byteLength) == 0) {
            found = true;
        }
    }

    return found ? trueObject : falseObject;
}

void str_print(PyString* str, bool quote) {
    if (quote) {
        printf(str_repr(str)->data);
    } else {
        printf(str_str(str)->data);
    }
}

PyString* str_str(PyObject* obj) {
    return (PyString*) obj;
}

PyString* str_repr(PyObject* obj) {
    PyString* result = str_create("'");
    result = str_concat(result, obj);
    str_appendStr(result, "'");
    return result;
}

void str_appendStr(PyString* strObj, char* str) {
    int len = strlen(str);
    int newLen = strObj->byteLength + len;

    strObj->data = realloc(strObj->data, newLen + 1);
    memcpy(strObj->data + strObj->byteLength, str, len);
    strObj->data[newLen] = '\0';
    strObj->byteLength = newLen;
    strObj->codePointLength += utf8_count(strObj->data, strObj->codePointLength);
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

unsigned int utf8_decode(const unsigned char* str, int* width) {
    unsigned char lead = str[0];
    *width = utf8_width(lead);

    if (*width == 1) {
        return lead;
    }

    static const unsigned char leadMasks[] = {0, 0, 0x1F, 0x0F, 0x07};
    unsigned int cp = lead & leadMasks[*width];

    for (int j = 1; j < *width; j++) {
        cp = (cp << 6) | (str[j] & 0x3F);
    }
    return cp;
}

int codePointIndexToByteOffset(PyString* str, int cpIndex) {
    if (cpIndex < 0) cpIndex += str->codePointLength;
    if (cpIndex < 0) cpIndex = 0;
    if (cpIndex > str->codePointLength) cpIndex = str->codePointLength;

    int offset = 0;
    for (int i = 0; i < cpIndex; i++) {
        offset += utf8_width(str->data[offset]);
    }
    return offset;
}

//TODO: Check and test
bool isWhitespaceCodePoint(unsigned int cp) {
    return (cp >= 0x09 && cp <= 0x0D)         // TAB, LF, VT, FF, CR   (bidi S/B)
        || (cp >= 0x1C && cp <= 0x1F)         // FS, GS, RS, US         (bidi B)
        || cp == 0x20                         // SPACE                  (Zs)
        || cp == 0x85                         // NEXT LINE              (bidi B)
        || cp == 0xA0                         // NO-BREAK SPACE         (Zs)
        || cp == 0x1680                       // OGHAM SPACE MARK       (Zs)
        || (cp >= 0x2000 && cp <= 0x200A)     // EN QUAD .. HAIR SPACE  (Zs)
        || cp == 0x2028 || cp == 0x2029       // LINE/PARA SEPARATOR    (bidi B)
        || cp == 0x202F                       // NARROW NO-BREAK SPACE  (Zs)
        || cp == 0x205F                       // MEDIUM MATH SPACE      (Zs)
        || cp == 0x3000;                      // IDEOGRAPHIC SPACE      (Zs)
}

int whitespaceWidthAt(const unsigned char* data, int i) {
    int width;
    unsigned int cp = utf8_decode(data + i, &width);
    return isWhitespaceCodePoint(cp) ? width : 0;
}