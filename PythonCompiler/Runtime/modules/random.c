#include "random.h"
#include <stddef.h>
#include <stdlib.h>
#include <time.h>

#include "runtime.h"
#include "util.h"
#include "objects/module.h"

Module* random_initModule() {
    Module* random = module_create(str_create("random"), NULL);

    //TODO: Is this helper ok? Are these funcs considered "builtin" funcs?
    Signature* seedSig = signature_create(list_create(2, noneObject, pyObject_create_int(2)), 0, list_fromStrings(2, "a", "version"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(random, "seed", random_seed, seedSig);

    registerBuiltinFunc(random, "random", random_random);

    Signature* randintSig = signature_create(0, 0, list_fromStrings(2, "a", "b"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(random, "randint", random_randint, randintSig);

    return random;
}

// random.seed(a=None, version=2)
//TODO: Return noneObject instead of void?
void random_seed(PyObject* a) {
    if (a == NULL || a->type == NONE) {
        //TODO: This resolution is only seconds, use something else
        srand(time(NULL));
    } else {
        srand(pyObject_cast_int(a));
    }
}

// random.random()
// Return the next random floating-point number in the range 0.0 <= X < 1.0
PyObject* random_random() {
    return pyObject_create_float(rand() / (RAND_MAX + 1.0));
}

// random.randint(a, b)
// Return a random integer N such that a <= N <= b
PyObject* random_randint(PyObject* a, PyObject* b) {
    int64_t min = pyObject_cast_int(a);
    int64_t max = pyObject_cast_int(b);
    return pyObject_create_int(min + rand() % (max - min + 1));
}