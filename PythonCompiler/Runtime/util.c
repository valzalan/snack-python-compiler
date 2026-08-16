#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#include <stdarg.h>
#include "util.h"
#include "extern.h"
#include "object.h"
#include "runtime.h"

int max(int a, int b) {
    return a > b ? a : b;
}

int min(int a, int b) {
    return a < b ? a : b;
}

int convertToIndex(PyObject* obj, int size, bool clamp) {
    debugPrint("convertToIndex(obj: %p, size: %d, clamp: %d)\n", obj, size, clamp);
    if (obj->type != INT) {
        printf("RUNTIME ERROR: Index must be an integer!\n");
        panic();
    }
    int index = obj->intValue;
    if (index < 0) {
        index = clamp ? max(size + index, 0) : size + index;
    }

    if (clamp) index = min(index, size - 1);

    if (index < 0 || index >= size) {
        printf("RUNTIME ERROR: Index %d is out of bounds.\n", index);
        panic();
    }
    debugPrint("result: %d\n", index);
    return index;
}

void normalizeSlice(Slice* result, int size, PyObject* start, PyObject* end, PyObject* step) {
    debugPrint("normalizeSlice(size: %d, start: %p, end: %p, step: %p)\n", size, start, end, step);
    bool isReverse = step->type == INT && step->intValue < 0;

    int startIndex = isReverse ? size - 1 : 0;
    if (start->type != NONE) startIndex = convertToIndex(start, size, true);
    result->start = startIndex;

    int endIndex = isReverse ? -1 : size;
    if (end->type == INT) {
        //NOTE: Clamping larger values to index would be 1 short, those should stay list->size
        if (end->intValue < size) {
            endIndex = convertToIndex(end, size, true);
        }
    } else if (end->type != NONE) {
        printf("RUNTIME ERROR: end must be an integer!\n");
        panic();
    }
    result->end = endIndex;

    int stepIndex = 1;
    if (step->type == INT) {
        stepIndex = step->intValue;
    } else if (step->type != NONE) {
        printf("RUNTIME ERROR: step must be an integer!\n");
        panic();
    }
    result->step = stepIndex;
}

int sizeOfSlice_int(int start, int end, int step) {
    return (max(start, end) - min(start, end)) / step;
}

int sizeOfSlice(Slice* slice) {
    return sizeOfSlice_int(slice->start, slice->end, slice->step);
}

unsigned long hash_string(char* str) {
    unsigned long hash = 5381;
    int c;

    // Cast to unsigned char* to ensure character values are treated as positive integers
    unsigned char *u_str = (unsigned char *) str;

    while ((c = *u_str++)) {
        hash = ((hash << 5) + hash) + c;
    }
    return hash;
}

uint64_t hash_numeric(double canonicalValue) {
    // Handle -0.0 vs 0.0 (they have different bits but are equal)
    if (canonicalValue == 0.0) canonicalValue = 0.0;

    uint64_t bits;
    memcpy(&bits, &canonicalValue, sizeof(uint64_t));
    return bits;
}

void** allocate_ptr_array(int count, ...) {
    void** arr = malloc(count * sizeof(void*));
    va_list args;
    va_start(args, count);
    for(int i = 0; i < count; i++) {
        arr[i] = va_arg(args, void*);
    }
    va_end(args);
    return arr;
}