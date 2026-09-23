#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include <stdarg.h>
#include "class.h"
#include "extern.h"
#include "instance.h"
#include "runtime.h"
#include "string.h"

Class* class_create(char* name, int baseCount, ...) {
    debugPrint("class_create(name: %p, baseCount: %d)\n", name, baseCount);
    Class* class = calloc(1, sizeof(Class));
    class->base.type = CLASS;
    class->name = strdup(name);
    class->attrs = dict_create(0);
    class->bases = tuple_create(0);

    va_list baseArgs;
    va_start(baseArgs, baseCount);
    for (int i = 0; i < baseCount; i++) {
        tuple_append(class->bases, va_arg(baseArgs, PyObject*));
    }
    va_end(baseArgs);
    class_setAttribute(class, (PyObject*) str_create("__bases__"), (PyObject*) class->bases);

    class->mro = class_computeMro(class);
    class_setAttribute(class, (PyObject*) str_create("__mro__"), (PyObject*) class->mro);

    debugPrint("class: %p\n", class);
    return class;
}

void class_setAttribute(Class* cls, PyObject* attr, PyObject* value) {
    debugPrint("class_setAttribute(cls: %p, attr: %p, value: %p)\n", cls, attr, value);
    dict_setItem(cls->attrs, attr, value);
}

//TODO: Can attr be char* here?
PyObject* class_getAttribute(Class* cls, PyObject* attr) {
    debugPrint("class_getAttribute(cls: %p, attr: %p)\n", cls, attr);
    PyObject* result = class_getAttributeOrNull(cls, attr);
    if (result != NULL) return result;
    printf("RUNTIME ERROR: Attribute ");
    str_print((PyString*) attr, true);
    printf("not found on class.\n");
    panic();
}

PyObject* class_getAttributeOrNull(Class* cls, PyObject* attr) {
    debugPrint("class_getAttributeOrNull(cls: %p, attr: %p)\n", cls, attr);
    for (int i = 0; i < cls->mro->size; i++) {
        Class* base = (Class*) cls->mro->head[i];
        PyObject* result = dict_getItem(base->attrs, attr, false);
        if (result != NULL) return result;
    }
    return NULL;
}

//TODO: Inline maybe?
void class_print(Class* cls) {
    //eg.: <class '__main__.A'>
    //TODO: Print actual module name too
    printf("<class '__main__.%s'>", cls->name);
}

// Helper function to compute MRO
Class* pickGoodHead(Class** seq[], int* cursors, int* lens, int seqCount, bool* done) {
    *done = true;
    for (int i = 0; i < seqCount; i++) {
        // exhausted
        if (cursors[i] >= lens[i]) continue;
        *done = false;
        Class* head = seq[i][cursors[i]];

        bool inSomeTail = false;
        for (int j = 0; j < seqCount && !inSomeTail; j++) {
            for (int k = cursors[j] + 1; k < lens[j]; k++) {
                if (seq[j][k] == head) inSomeTail = true;
            }
        }

        if (!inSomeTail) return head;
    }
    return NULL;
}

PyTuple* class_computeMro(Class* class) {
    PyTuple* result = tuple_create(0);

    int baseCount = class->bases->size;
    int seqCount = baseCount + 1;

    Class** seq[seqCount];
    int lens[seqCount];
    int cursors[seqCount];
    // init cursors to 0
    for (int i = 0; i < seqCount; i++) cursors[i] = 0;

    // eg: L[B], L[C]
    for (int i = 0; i < baseCount; i++) {
        Class* base = (Class*) class->bases->head[i];
        lens[i] = base->mro->size;
        seq[i] = (Class**) base->mro->head;
    }

    // the direct bases in order
    seq[baseCount] = (Class**) class->bases->head;
    lens[baseCount] = baseCount;

    // start with itself
    tuple_append(result, (PyObject*) class);

    // while any sequence in sequences is non-empty
    for (;;) {
        bool done;
        Class* candidate = pickGoodHead(seq, cursors, lens, seqCount, &done);
        if (done) break;
        if (candidate == NULL) {
            printf("RUNTIME ERROR: inconsistent hierarchy, no valid linearization found\n");
            panic();
        }

        tuple_append(result, (PyObject*) candidate);

        // remove the candidate from the front of every sequence that starts with it
        for (int i = 0; i < seqCount; i++) {
            if (cursors[i] < lens[i] && seq[i][cursors[i]] == candidate) {
                cursors[i]++;
            }
        }
    }

    return result;
}