#ifndef PY_OBJ_H
#define PY_OBJ_H
#include <stdbool.h>
#include <stdint.h>
#include "pyType.h"

//TODO: Maybe rename back to PyObject? lol
typedef struct PyObj {
    enum PyType type;
    // The union means all these fields share the same 8 bytes of memory!
    union {
        int intValue;
        double floatValue;
        bool boolValue;
        char* strValue;
        uint64_t rawBits; // Overlay to read the raw bits
    };
} PyObj;

#endif //PY_OBJ_H
