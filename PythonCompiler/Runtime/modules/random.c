#include "random.h"
#include <stddef.h>
#include <stdlib.h>
#include <time.h>
#include "runtime.h"
#include "util.h"
#include "objects/float.h"
#include "objects/module.h"
#include "objects/int.h"

Module* random_initModule() {
    Module* random = module_create(str_create("random"), NULL);

    //TODO: Is this helper ok? Are these funcs considered "builtin" funcs?
    Signature* seedSig = signature_create(list_create(2, noneObject, int_newFrom(2)), 0, list_fromStrings(2, "a", "version"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(random, "seed", random_seed, seedSig);

    registerBuiltinFunc(random, "random", random_random);

    Signature* randintSig = signature_create(0, 0, list_fromStrings(2, "a", "b"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(random, "randint", random_randint, randintSig);

    srand(random_entropy());

    return random;
}

unsigned int random_entropy() {
#ifdef _WIN32
    // TODO: Use proper entropy on windows too, this is pretty bad.
    time_t t = clock() ^ time(NULL);
    return (uint64_t) t ^ (uintptr_t) &t;
#else
    return (unsigned int) arc4random();
#endif
}

// random.seed(a=None, version=2)
//TODO: Return noneObject instead of void?
void random_seed(PyObject* a) {
    if (a == NULL || a->typeTag == NONE) {
        srand(random_entropy());
    } else {
        srand(pyObject_convertToInt(a));
    }
}

// random.random()
// Return the next random floating-point number in the range 0.0 <= X < 1.0
PyObject* random_random() {
    return float_newFrom(rand() / (RAND_MAX + 1.0));
}

// random.randint(a, b)
// Return a random integer N such that a <= N <= b
PyObject* random_randint(PyObject* a, PyObject* b) {
    int64_t min = pyObject_convertToInt(a);
    int64_t max = pyObject_convertToInt(b);
    return int_newFrom(min + rand() % (max - min + 1));
}