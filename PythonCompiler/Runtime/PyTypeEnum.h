#ifndef PYTYPE_H
#define PYTYPE_H

//NOTE: Keep in sync with C# enum? We don't pass type as an int currently though
enum PyTypeEnum {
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
    SLICE,

    MODULE,
    TYPE,
    //TODO: What should this be called? Object?
    INSTANCE,
    SUPER,
    ITERATOR,
    ZIP,

    METHOD,
    FUNCTION
};

#endif // PYTYPE_H
