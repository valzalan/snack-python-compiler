print("--- empty class ---")
class Empty:
    pass

print(Empty.__name__)                 # Empty
print(type(Empty))                    # <class 'type'>
print(Empty.__bases__)                # (<class 'object'>,)
print(Empty.__mro__)                  # (<class 'Empty'>, <class 'object'>)
# print(Empty.__doc__)                  # None

print("--- empty class instantiation ---")
e = Empty()
print(type(e))                        # <class 'Empty'>
print(type(e) is Empty)               # True
print(isinstance(e, Empty))           # True
print(isinstance(e, object))          # True

print("--- class with class attributes + augassign in class body ---")
class Counter:
    count = 0
    (x, y) = 1, 2
    count += 1

print(Counter.count, Counter.x, Counter.y)

print("--- class with methods ---")
class Greeter:
    def greet(self):
        return "hello"

g = Greeter()
print(g.greet())                      # hello
print(type(g) is Greeter)             # True

print("--- class body executes at definition time ---")
print("before class")
class SideEffect:
    print("inside class body")
    value = 42
print("after class")
print(SideEffect.value)               # 42

# print("--- class with a docstring ---")
# class Documented:
#     """This is a docstring."""
#     pass
# 
# print(Documented.__doc__)             # This is a docstring.

print("--- multiple instances are distinct objects ---")
class Point:
    def __init__(self, x, y):
        self.x = x
        self.y = y

p1 = Point(1, 2)
p2 = Point(3, 4)
print(p1.x, p1.y)                     # 1 2
print(p2.x, p2.y)                     # 3 4
print(p1 is p2)                       # False

print("--- __init__ with default arguments ---")
class Box:
    def __init__(self, label="default"):
        self.label = label

print(Box().label)                    # default
print(Box("custom").label)            # custom

print("----- Class vs instance properties -----")

print("--- class attribute is shared across instances ---")
class Dog:
    species = "canine"

d1 = Dog()
d2 = Dog()
print(d1.species)                     # canine
print(d2.species)                     # canine
print(Dog.species)                    # canine
print(d1.species is d2.species)       # True

print("--- changing a class attribute affects all instances ---")
Dog.species = "canis"
print(d1.species)                     # canis
print(d2.species)                     # canis

print("--- instance attribute shadows a class attribute ---")
d1.species = "doggo"
print(d1.species)                     # doggo
print(d2.species)                     # canis
print(Dog.species)                    # canis

# print("--- deleting an instance attribute reveals the class attribute ---")
# del d1.species
# print(d1.species)                     # canis

print("--- mutable class attribute is shared (list) ---")
class Shared:
    items = []

s1 = Shared()
s2 = Shared()
s1.items.append(1)
print(s1.items)                       # [1]
print(s2.items)                       # [1]
print(Shared.items)                   # [1]

print("--- assigning to the attribute replaces instead of mutating ---")
s1.items = [2]
print(s1.items)                       # [2]
print(s2.items)                       # [1]
print(Shared.items)                   # [1]

print("--- instance __dict__ ---")
class Attrs:
    def __init__(self):
        self.a = 1
        self.b = 2

o = Attrs()
print(o.__dict__)                     # {'a': 1, 'b': 2}
o.c = 3
print(o.__dict__)                     # {'a': 1, 'b': 2, 'c': 3}

print("--- getattr / setattr / hasattr / delattr ---")
print(hasattr(o, "a"))                # True
print(hasattr(o, "missing"))          # False
print(getattr(o, "a"))                # 1
print(getattr(o, "missing", 99))      # 99
setattr(o, "d", 4)
print(o.d)                            # 4
# delattr(o, "d")
# print(hasattr(o, "d"))                # False

print("--- class attribute is not an instance attribute ---")
class HasAttr:
    x = 1

h = HasAttr()
print("x" in h.__dict__)              # False
print("x" in HasAttr.__dict__)        # True

print("----- Single inheritance -----")

print("--- basic method and attribute inheritance ---")
class Base:
    greeting = "from base"

    def hello(self):
        return "base hello"

class Derived(Base):
    pass

d = Derived()
print(d.greeting)                     # from base
print(d.hello())                      # base hello
print(isinstance(d, Base))            # True
print(isinstance(d, Derived))         # True
print(issubclass(Derived, Base))      # True
print(issubclass(Base, Derived))      # False
print(issubclass(Derived, object))    # True
print(Derived.__bases__)              # (<class 'Base'>,)
print(Derived.__mro__)                # (<class 'Derived'>, <class 'Base'>, <class 'object'>)

print("--- method override ---")
class Base2:
    def hello(self):
        return "base hello"

class Derived2(Base2):
    def hello(self):
        return "derived hello"

print(Base2().hello())                # base hello
print(Derived2().hello())             # derived hello

# TODO:!!
# print("--- calling a base method via zero-arg super() ---")
# class Base3:
#     def __init__(self):
#         self.value = 1
# 
#     def describe(self):
#         return "base:" + str(self.value)
# 
# class Derived3(Base3):
#     def __init__(self):
#         super().__init__()
#         self.value = 2
# 
#     def describe(self):
#         return "derived:" + str(self.value)
# 
# d3 = Derived3()
# print(d3.value)                       # 2
# print(d3.describe())                  # derived:2

print("--- calling a base method via explicit super(cls, self) ---")
class Base4:
    def hello(self):
        return "base4 hello"

class Derived4(Base4):
    def hello(self):
        return super(Derived4, self).hello() + " + derived4"

print(Derived4().hello())             # base4 hello + derived4

print("--- inherited __init__ runs when not overridden ---")
class A:
    def __init__(self):
        self.a = 1

class B(A):
    pass

b = B()
print(b.a)                            # 1

print("--- overridden __init__ without a super() call ---")
class C(A):
    def __init__(self):
        self.c = 3

c = C()
print(c.c)                            # 3
print(hasattr(c, "a"))                # False

print("--- deep inheritance chain ---")
class Level1:
    def __init__(self):
        self.level = 1

class Level2(Level1):
    def __init__(self):
        # TODO: ZERO ARG SUPER!
        # super().__init__()
        super(Level2, self).__init__()
        self.level += 1

class Level3(Level2):
    def __init__(self):
        # TODO: ZERO ARG SUPER
        # super().__init__()
        super(Level3, self).__init__()
        self.level += 1

print(Level3().level)                 # 3

print("--- attribute lookup walks the MRO ---")
class Grand:
    name = "grand"

class Parent(Grand):
    pass

class Child(Parent):
    pass

print(Child().name)                   # grand

print("--- subclass overrides an inherited class attribute ---")
class Parent2:
    tag = "parent"

class Child2(Parent2):
    tag = "child"

print(Parent2.tag)                    # parent
print(Child2.tag)                     # child

print("--- calling a base method explicitly by class name ---")
class Base5:
    def hi(self):
        return "hi from base"

class Derived5(Base5):
    def hi(self):
        return "hi from derived"

dd = Derived5()
print(Base5.hi(dd))                   # hi from base
print(Derived5.hi(dd))                # hi from derived

print("----- Multiple inheritance -----")

print("--- simple multiple inheritance (no shared base) ---")
class Left:
    def left_method(self):
        return "left"

class Right:
    def right_method(self):
        return "right"

class Both(Left, Right):
    pass

bo = Both()
print(bo.left_method())               # left
print(bo.right_method())              # right
print(Both.__bases__)                 # (<class 'Left'>, <class 'Right'>)
print(Both.__mro__)                   # (<class 'Both'>, <class 'Left'>, <class 'Right'>, <class 'object'>)
print(isinstance(bo, Left))           # True
print(isinstance(bo, Right))          # True

print("--- method resolution picks the first match (left to right) ---")
class MA:
    def who(self):
        return "A"

class MB:
    def who(self):
        return "B"

class MC(MA, MB):
    pass

class MD(MB, MA):
    pass

print(MC().who())                     # A
print(MD().who())                     # B

print("--- diamond inheritance: cooperative super() ---")
class Root:
    def __init__(self):
        self.trace = ["Root"]

    def who(self):
        return "Root"

class DLeft(Root):
    def __init__(self):
        # TODO: ZERO ARG SUPER
        # super().__init__()
        super(DLeft, self).__init__()
        self.trace.append("Left")

    def who(self):
        return "Left"

class DRight(Root):
    def __init__(self):
        # TODO: ZERO ARG SUPER!
        # super().__init__()
        super(DRight, self).__init__()
        self.trace.append("Right")

    def who(self):
        return "Right"

class Bottom(DLeft, DRight):
    def __init__(self):
        # TODO: ZERO ARG SUPER
        # super().__init__()
        super(Bottom, self).__init__()
        self.trace.append("Bottom")

print(Bottom.__mro__)                 # (<class 'Bottom'>, <class 'DLeft'>, <class 'DRight'>, <class 'Root'>, <class 'object'>)

bt = Bottom()
print(bt.who())                       # Left
print(bt.trace)                       # ['Root', 'Right', 'Left', 'Bottom']

print("--- cooperative super() method dispatch in a diamond ---")
class Animal:
    def describe(self):
        return "animal"

class Swimmer(Animal):
    def describe(self):
        # TODO: ZERO ARG SUPER!
        # return "swimmer -> " + super().describe()
        return "swimmer -> " + super(Swimmer, self).describe()

class Flyer(Animal):
    def describe(self):
        # TODO: ZERO ARG SUPER!
        # return "flyer -> " + super().describe()
        return "flyer -> " + super(Flyer, self).describe()

class Duck(Swimmer, Flyer):
    def describe(self):
        # TODO: ZERO ARG SUPER!
        # return "duck -> " + super().describe()
        return "duck -> " + super(Duck, self).describe()

print(Duck.__mro__)                   # (<class 'Duck'>, <class 'Swimmer'>, <class 'Flyer'>, <class 'Animal'>, <class 'object'>)
print(Duck().describe())              # duck -> swimmer -> flyer -> animal

print("--- cooperative __init__ building attributes across the MRO ---")
class Config:
    def __init__(self):
        self.base = 1

class Loggable(Config):
    def __init__(self):
        # TODO: ZERO ARG SUPER!
        # super().__init__()
        super(Loggable, self).__init__()
        self.logged = 2

class Serializable(Config):
    def __init__(self):
        # TODO: ZERO ARG SUPER!
        # super().__init__()
        super(Serializable, self).__init__()
        self.serialized = 3

class Service(Loggable, Serializable):
    def __init__(self):
        # TODO: ZERO ARG SUPER!
        # super().__init__()
        super(Service, self).__init__()
        self.ready = 4

s = Service()
print(s.base)                         # 1
print(s.logged)                       # 2
print(s.serialized)                   # 3
print(s.ready)                        # 4

print("--- issubclass with multiple bases ---")
print(issubclass(Duck, Animal))       # True
print(issubclass(Duck, Swimmer))      # True
print(issubclass(Duck, Flyer))        # True
print(issubclass(Swimmer, Flyer))     # False

print("--- isinstance with a tuple of types ---")
print(isinstance(Duck(), (Animal, Flyer)))   # True
print(isinstance(Duck(), (int, str)))        # False

print("----- Edge cases -----")

print("--- methods as attributes: bound vs unbound ---")
class Calc:
    def add(self, a, b):
        return a + b

calc = Calc()
bound = calc.add
print(bound(2, 3))                    # 5
print(Calc.add(calc, 4, 5))           # 9

print("--- a method returning self enables chaining ---")
class Builder:
    def __init__(self):
        self.parts = []

    def add(self, part):
        self.parts.append(part)
        return self

builder = Builder().add("a").add("b").add("c")
print(builder.parts)                  # ['a', 'b', 'c']

# print("--- classmethod ---")
# class Factory:
#     count = 0
# 
#     @classmethod
#     def increment(cls):
#         cls.count += 1
#         return cls.count
# 
#     @classmethod
#     def create(cls):
#         return cls()
# 
# print(Factory.increment())            # 1
# print(Factory.increment())            # 2
# print(Factory.count)                  # 2
# print(isinstance(Factory.create(), Factory))   # True

# print("--- staticmethod ---")
# class Math:
#     @staticmethod
#     def square(x):
#         return x * x
# 
# print(Math.square(6))                 # 36
# m = Math()
# print(m.square(7))                    # 49

# print("--- property (getter only) ---")
# class Circle:
#     def __init__(self, radius):
#         self.radius = radius
# 
#     @property
#     def diameter(self):
#         return self.radius * 2
# 
# circ = Circle(5)
# print(circ.diameter)                  # 10
# 
# print("--- property (getter + setter) ---")
# class Temperature:
#     def __init__(self, celsius):
#         self._celsius = celsius
# 
#     @property
#     def celsius(self):
#         return self._celsius
# 
#     @celsius.setter
#     def celsius(self, value):
#         self._celsius = value
# 
# temp = Temperature(20)
# print(temp.celsius)                   # 20
# temp.celsius = 30
# print(temp.celsius)                   # 30

# print("--- name mangling (__private) ---")
# class Secret:
#     def __init__(self):
#         self.__hidden = 42
# 
#     def reveal(self):
#         return self.__hidden
# 
# secret = Secret()
# print(secret.reveal())                # 42
# print(secret._Secret__hidden)         # 42

print("--- instance attribute created outside __init__ ---")
class Lazy:
    pass

lazy = Lazy()
lazy.dynamic = "added later"
print(lazy.dynamic)                   # added later

print("--- nested class ---")
class Outer:
    class Inner:
        value = "inner"

print(Outer.Inner.value)              # inner
print(Outer.Inner().value)            # inner

print("--- class defined inside a function (closure) ---")
def make_class(name):
    class C:
        def __init__(self):
            self.name = name
    return C

C1 = make_class("first")
C2 = make_class("second")
print(C1().name)                      # first
print(C2().name)                      # second

print("--- monkey-patching a method after definition ---")
class Plain:
    pass

def patched(self):
    return "patched"

Plain.patched = patched
print(Plain().patched())              # patched

print("--- a method using an attribute defined only in a subclass ---")
class Shape:
    def area(self):
        return self.width * self.height

class Rectangle(Shape):
    def __init__(self, w, h):
        self.width = w
        self.height = h

rect = Rectangle(3, 4)
print(rect.area())                    # 12

# print("--- __class__ attribute ---")
# class ClsAttr:
#     pass
# 
# ca = ClsAttr()
# print(ca.__class__ is ClsAttr)        # True
# print(ca.__class__.__name__)          # ClsAttr

print("--- classes themselves are objects ---")
class SomeClass:
    pass

print(issubclass(SomeClass, object))  # True
print(isinstance(SomeClass, object))  # True
print(isinstance(SomeClass, type))    # True