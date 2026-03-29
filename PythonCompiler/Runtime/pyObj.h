#ifndef PY_OBJ_H
#define PY_OBJ_H
#include <stdbool.h>
#include <stdint.h>
#include "pyType.h"

//TODO: Maybe rename to PyLiteral or PyPrimitive?
// I think this will only be used to just hold primitives. Or ptrs as well?
// It will probably hold pointers as well, not really just a primitive container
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
