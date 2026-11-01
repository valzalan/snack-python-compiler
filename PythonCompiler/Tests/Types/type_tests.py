print("----- type type -----")
print(type)                        # <class 'type'>
print(type(type))                  # <class 'type'>
print(type(type) is type)          # True
print(type.__name__)               # type
print(type.__base__)               # <class 'object'>
print(type.__bases__)              # (<class 'object'>,)
print(type.__mro__)                # (<class 'type'>, <class 'object'>)