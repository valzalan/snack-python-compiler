print("----- super type -----")
print(super)                        # <class 'super'>
print(type(super))                  # <class 'type'>
print(super.__name__)               # super
print(super.__base__)               # <class 'object'>
print(super.__bases__)              # (<class 'object'>,)
print(super.__mro__)                # (<class 'super'>, <class 'object'>)