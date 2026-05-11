#ifndef PYTYPE_H
#define PYTYPE_H

//NOTE: Keep in sync with C# enum! We don't pass type as an int currently though
enum PyType {
    NONE,

    INT,
    FLOAT,
    BOOL,
    STRING,

    LIST,
    TUPLE,
    DICT,
    SET,
    RANGE,

    CLASS,
    //TODO?????? Maybe this does not make sense?
    INSTANCE,
};

#endif // PYTYPE_H
