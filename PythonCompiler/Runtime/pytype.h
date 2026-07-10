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

    //TODO: This could actually be "type" type. print(type(MyClass) returns "type?
    CLASS,
    //TODO?????? Maybe this does not make sense? It does but it might be called "OBJECT"
    INSTANCE,

    METHOD,
    FUNCTION
};

#endif // PYTYPE_H
