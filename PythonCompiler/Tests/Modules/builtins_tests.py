print("----- isinstance: exact builtin types -----")
print(isinstance(42, int))           # True
print(isinstance(3.14, float))       # True
print(isinstance("hi", str))         # True
print(isinstance(True, bool))        # True
print(isinstance([1, 2], list))      # True
print(isinstance((1,), tuple))       # True
print(isinstance({1: 2}, dict))      # True
print(isinstance({1}, set))          # True
print(isinstance(range(3), range))   # True
print(isinstance(None, type(None)))  # True

print("----- isinstance: type mismatches -----")
print(isinstance(0, float))          # False
print(isinstance("0", int))          # False
print(isinstance(5, bool))           # False
print(isinstance([], tuple))         # False

print("----- isinstance: subclass relationships -----")
print(isinstance(True, int))         # True
print(isinstance(True, float))       # False
print(isinstance(1, object))         # True

print("----- isinstance: single inheritance -----")
class Base:
    base = 1
class Derived(Base):
    derived = 2
class Leaf(Derived):
    leaf = 3

b = Base()
d = Derived()
l = Leaf()
print(isinstance(b, Base))           # True
print(isinstance(d, Base))           # True
print(isinstance(l, Base))           # True
print(isinstance(b, Derived))        # False
print(isinstance(d, Leaf))           # False

print("----- isinstance: multiple inheritance -----")
class Animal:
    kingdom = "Animalia"
class Swimmer(Animal):
    swims = True
class Flyer(Animal):
    flies = True
class Duck(Swimmer, Flyer):
    quacks = True

duck = Duck()
swimmer = Swimmer()
print(isinstance(duck, Duck))        # True
print(isinstance(duck, Swimmer))     # True
print(isinstance(duck, Flyer))       # True
print(isinstance(duck, Animal))      # True
print(isinstance(swimmer, Duck))     # False

print("----- isinstance: tuple of types -----")
print(isinstance(5, (int,)))                 # True
print(isinstance(5, (str, int)))             # True
print(isinstance(5, (str, float)))           # False
print(isinstance(True, (str, int)))          # True
print(isinstance(duck, (Swimmer, Flyer)))    # True
print(isinstance(duck, (int, float)))        # False
print(isinstance(5, ()))                     # False
print(isinstance(duck, (Duck, Duck)))        # True

print("----- isinstance: class objects / metaclass -----")
print(isinstance(int, type))         # True
print(isinstance(int, object))       # True
print(isinstance(int, int))          # False
print(isinstance(type, type))        # True
print(isinstance(object, object))    # True
print(isinstance(duck, type))        # False
print(isinstance(None, (int, type(None))))   # True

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

print("----- super type -----")
print(super)                        # <class 'super'>
print(type(super))                  # <class 'type'>
print(super.__name__)               # super
print(super.__base__)               # <class 'object'>
print(super.__bases__)              # (<class 'object'>,)
print(super.__mro__)                # (<class 'super'>, <class 'object'>)

print("----- type type -----")
print(type)                        # <class 'type'>
print(type(type))                  # <class 'type'>
print(type(type) is type)          # True
print(type.__name__)               # type
print(type.__base__)               # <class 'object'>
print(type.__bases__)              # (<class 'object'>,)
print(type.__mro__)                # (<class 'type'>, <class 'object'>)

print("----- zip type -----")
print(zip)
print(type(zip()))
print(zip.__name__)
print(zip.__base__)
print(zip.__bases__)
print(zip.__mro__)

print("----- zip -----")
for pair in zip([1, 2, 3], [4, 5, 6]):
    print(pair)

for pair in zip([1, 2, 3, 4], [10, 20]):
    print(pair)

for triple in zip([1, 2, 3], (4, 5, 6), range(7, 10)):
    print(triple)

print(tuple(zip([], [])))
print(tuple(zip([1, 2, 3], [])))
print(tuple(zip([1, 2, 3], [4, 5, 6])))
print(dict(zip(["a", "b", "c"], [1, 2, 3])))
print(tuple(zip([1, 2, 3], [4, 5], strict=False)))
print(tuple(zip([1, 2, 3], [4, 5, 6], strict=True)))

z = zip([1, 2], [3, 4])
print(tuple(z))
print(tuple(z))