print("----- object type -----")
print(object)                        # <class 'object'>
print(type(object))                  # <class 'type'>
print(object.__name__)               # object
print(object.__base__)               # None
print(object.__bases__)              # ()
print(object.__mro__)                # (<class 'object'>,)

print("----- object(): -----")
print(type(object()))                # <class 'object'>
print(isinstance(object(), object))  # True