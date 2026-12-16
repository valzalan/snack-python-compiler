# <class 'int'>
# <class 'type'>
# <class 'type'>
# {'__new__': <built-in method __new__ of type object at 0x101482420>, '__repr__': <slot wrapper '__repr__' of 'int' objects>, '__hash__': <slot wrapper '__hash__' of 'int' objects>, '__lt__': <slot wrapper '__lt__' of 'int' objects>, '__le__': <slot wrapper '__le__' of 'int' objects>, '__eq__': <slot wrapper '__eq__' of 'int' objects>, '__ne__': <slot wrapper '__ne__' of 'int' objects>, '__gt__': <slot wrapper '__gt__' of 'int' objects>, '__ge__': <slot wrapper '__ge__' of 'int' objects>, '__add__': <slot wrapper '__add__' of 'int' objects>, '__radd__': <slot wrapper '__radd__' of 'int' objects>, '__sub__': <slot wrapper '__sub__' of 'int' objects>, '__rsub__': <slot wrapper '__rsub__' of 'int' objects>, '__mul__': <slot wrapper '__mul__' of 'int' objects>, '__rmul__': <slot wrapper '__rmul__' of 'int' objects>, '__mod__': <slot wrapper '__mod__' of 'int' objects>, '__rmod__': <slot wrapper '__rmod__' of 'int' objects>, '__divmod__': <slot wrapper '__divmod__' of 'int' objects>, '__rdivmod__': <slot wrapper '__rdivmod__' of 'int' objects>, '__pow__': <slot wrapper '__pow__' of 'int' objects>, '__rpow__': <slot wrapper '__rpow__' of 'int' objects>, '__neg__': <slot wrapper '__neg__' of 'int' objects>, '__pos__': <slot wrapper '__pos__' of 'int' objects>, '__abs__': <slot wrapper '__abs__' of 'int' objects>, '__bool__': <slot wrapper '__bool__' of 'int' objects>, '__invert__': <slot wrapper '__invert__' of 'int' objects>, '__lshift__': <slot wrapper '__lshift__' of 'int' objects>, '__rlshift__': <slot wrapper '__rlshift__' of 'int' objects>, '__rshift__': <slot wrapper '__rshift__' of 'int' objects>, '__rrshift__': <slot wrapper '__rrshift__' of 'int' objects>, '__and__': <slot wrapper '__and__' of 'int' objects>, '__rand__': <slot wrapper '__rand__' of 'int' objects>, '__xor__': <slot wrapper '__xor__' of 'int' objects>, '__rxor__': <slot wrapper '__rxor__' of 'int' objects>, '__or__': <slot wrapper '__or__' of 'int' objects>, '__ror__': <slot wrapper '__ror__' of 'int' objects>, '__int__': <slot wrapper '__int__' of 'int' objects>, '__float__': <slot wrapper '__float__' of 'int' objects>, '__floordiv__': <slot wrapper '__floordiv__' of 'int' objects>, '__rfloordiv__': <slot wrapper '__rfloordiv__' of 'int' objects>, '__truediv__': <slot wrapper '__truediv__' of 'int' objects>, '__rtruediv__': <slot wrapper '__rtruediv__' of 'int' objects>, '__index__': <slot wrapper '__index__' of 'int' objects>, 'conjugate': <method 'conjugate' of 'int' objects>, 'bit_length': <method 'bit_length' of 'int' objects>, 'bit_count': <method 'bit_count' of 'int' objects>, 'to_bytes': <method 'to_bytes' of 'int' objects>, 'from_bytes': <method 'from_bytes' of 'int' objects>, 'as_integer_ratio': <method 'as_integer_ratio' of 'int' objects>, '__trunc__': <method '__trunc__' of 'int' objects>, '__floor__': <method '__floor__' of 'int' objects>, '__ceil__': <method '__ceil__' of 'int' objects>, '__round__': <method '__round__' of 'int' objects>, '__getnewargs__': <method '__getnewargs__' of 'int' objects>, '__format__': <method '__format__' of 'int' objects>, '__sizeof__': <method '__sizeof__' of 'int' objects>, 'is_integer': <method 'is_integer' of 'int' objects>, 'real': <attribute 'real' of 'int' objects>, 'imag': <attribute 'imag' of 'int' objects>, 'numerator': <attribute 'numerator' of 'int' objects>, 'denominator': <attribute 'denominator' of 'int' objects>, '__doc__': "int([x]) -> integer\nint(x, base=10) -> integer\n\nConvert a number or string to an integer, or return 0 if no arguments\nare given.  If x is a number, return x.__int__().  For floating-point\nnumbers, this truncates towards zero.\n\nIf x is not a number or if base is given, then x must be a string,\nbytes, or bytearray instance representing an integer literal in the\ngiven base.  The literal can be preceded by '+' or '-' and be surrounded\nby whitespace.  The base defaults to 10.  Valid bases are 0 and 2-36.\nBase 0 means to interpret the base from the string as an integer\niteral.\n>>> int('0b100', base=0)\n4"}
# <slot wrapper '__getattribute__' of 'object' objects>
# True

# print(type(type))

# def f():
#     x = "func"
#     class C:
#         got = x      # NameError — skips f's local, only checks global
#         x = "class"
#     
#     print(C().got)
# 
# f()

# 1
# 2
# big
# 5
# 3
# yes no
# [0, 2, 4]
# [0, 1, -2, 3]
# 1

print("hello world")

# def fibonacci(n):
#     if n <= 0:
#         return []
#     seq = [0, 1]
#     while len(seq) < n:
#         seq.append(seq[-1] + seq[-2])
#     return seq[:n]
# 
# 
# # print(fibonacci(50))  # [0, 1, 1, 2, 3, 5, 8, 13, 21, 34]
# 
# for i in range(1000):
#     print(fibonacci(30))
# 
# 
# 
# def compound_interest(principal, rate, time):
#     x = 1 + rate / 100
#     y = x ** time
#     amount = principal * y
#     ci = amount - principal
#     print(ci)
# 
# 
# for i in range(1000):
#     compound_interest(10000, 10, 5)
# 
# 
# def factorial(num):
#     f = 1
#     for i in range(1, num + 1):
#         f *= i
#     print("The factorial of")
#     print(num)
#     print("is")
#     print(f)
# 
# for i in range(1000):
#     factorial(6)



# print(1 if True else 2)                 # 1
# print(1 if False else 2)                # 2
# 
# x = 7
# print("big" if x > 5 else "small")      # big
# 
# print((1 if False else 2) + 3)          # 5
# print(1 if 0 else 2 if 0 else 3)        # 3
# 
# def f(v):
#     return "yes" if v else "no"
# 
# print(f(True), f(False))                # yes no
# 
# print([i for i in range(6) if i % 2 == 0])        # [0, 2, 4]
# print([i if i % 2 else -i for i in range(4)])     # [0, 1, -2, 3]
# 
# def boom():
#     print("boom")
#     return 99
# 
# print(1 if True else boom())            # 1, "boom" must NOT print

# x = 10
# 
# l[0].x = 5
# print(a.x)


    
# s = {1}
# s.update([2, 3], {4}, "ab")
# print(s)


# print(int.denominator)
# print(int.imag)
# print(int.numerator)
# print(int.real)
# 
# n = 5
# print(n.denominator)   # 1
# print(n.numerator)     # 5
# print(n.real)          # 5
# print(n.imag)          # 0
# 
# 
# print(dir(int))               # every attribute name, including __dunders__
# help(int)                # prose docs
# import inspect
# print(inspect.getmembers(int))  # (name, value) pairs, filterable

    
# x = 1
# print(x.__getattribute__("__init__"))


# TODO: Continue with this when we do the dunders actually
# def myadd(a, b):
#     return "LOOL"
# 
# int.__add__ = myadd
# 
# attr = "__add__"
# 
# setattr(int, attr, myadd)
# 
# a = 1
# b = 2
# print(1 + 2)

# print("----- super type -----")
# print(super)                        # <class 'object'>
# print(type(super))                  # <class 'type'>
# print(super.__name__)               # object
# print(super.__base__)               # None
# print(super.__bases__)              # ()
# print(super.__mro__)                # (<class 'object'>,)


# print(super())
# print(type(super()))

# print("Basic inheritance:")
# class Base:
#     def __init__(self):
#         print("Base.__init__")
#         self.a = 1
# 
#     def print(self):
#         print("Base.print")
# 
# class Derived(Base):
#     def __init__(self):
#         print("Derived.__init__")
#         super(Derived, self).__init__()
#         self.a = 10
#         self.b = 2
# 
#     def print(self):
#         print("Derived.print")
# 
# x = Base()
# print(x.a)
# x.print()
# 
# x = Derived()
# print(x.a)
# print(x.b)
# x.print()




# def binit(b):
#     b.y = "yay"
# 
# class Base:
#     x = 0
# 
#     def __init__(self):
#         self.y = 1
# 
# b1 = Base()
# print(b1.x)
# print(b1.y)


# Base.__init__ = binit
# setattr(Base, "__init__", binit)
# 
# b2 = Base()
# print(b2.y)








# b = Base()
# print(b)

# class Base:
#     base = 1
# class Derived(Base):
#     derived = 2
# class Leaf(Derived):
#     leaf = 3
# 
# b = Base()

# d = Derived()
# l = Leaf()

# print(isinstance(b, Base))           # True


# print(isinstance(d, Base))           # True
# print(isinstance(l, Base))           # True
# print(isinstance(b, Derived))        # False
# print(isinstance(d, Leaf))           # False

# i = 1
# f = 1.1
# 
# print(i + i)
# print(i + f) 
# print(f + i)
# print(f + f)

# print(list(range(5)))

# print(slice.__mro__)
# print(range.__mro__)

# <class 'object'>
# object
# (<class 'object'>,)
# <class 'int'>
# int
# (<class 'int'>, <class 'object'>)
# <class 'float'>
# float
# (<class 'float'>, <class 'object'>)
# <class 'bool'>
# bool
# (<class 'bool'>, <class 'int'>, <class 'object'>)
# <class 'NoneType'>
# NoneType
# (<class 'NoneType'>, <class 'object'>)
# <class 'list'>
# list
# (<class 'list'>, <class 'object'>)
# <class 'dict'>
# dict
# (<class 'dict'>, <class 'object'>)
# <class 'set'>
# set
# (<class 'set'>, <class 'object'>)
# <class 'str'>
# str
# (<class 'str'>, <class 'object'>)

# print(int)
# print(type(1))
# print(int(1))

# print(dir(int))


# print(hash(-1) == hash(-2))

# print(int.__new__(int, 1))
# 
# print(int.__init__)


# object
# <class 'object'>
# t = type(type(object))
# print(t)
# print(t.__name__)
# print(t.__mro__)
# 
# print(object)
# # object
# print(object.__name__)
# # (<class 'object'>,)
# print(object.__mro__)
# 
# # int
# # <class 'int'>
# print(int)
# # int
# print(int.__name__)
# # (<class 'int'>, <class 'object'>)
# print(int.__mro__)
# 
# # float
# # <class 'float'>
# print(float)
# # float
# print(float.__name__)
# # (<class 'float'>, <class 'object'>)
# print(float.__mro__)
# 
# # bool
# # <class 'bool'>
# print(bool)
# # bool
# print(bool.__name__)
# # (<class 'bool'>, <class 'int'>, <class 'object'>)
# print(bool.__mro__)
# 
# # none
# # <class 'NoneType'>
# print(type(None))
# # NoneType
# print(type(None).__name__)
# # (<class 'NoneType'>, <class 'object'>)
# print(type(None).__mro__)
# 
# # list
# # <class 'list'>
# print(list)
# # list
# print(list.__name__)
# # (<class 'list'>, <class 'object'>)
# print(list.__mro__)
# 
# # dict
# # <class 'dict'>
# print(dict)
# # dict
# print(dict.__name__)
# # (<class 'dict'>, <class 'object'>)
# print(dict.__mro__)
# 
# # set
# # <class 'set'>
# print(set)
# # set
# print(set.__name__)
# # (<class 'set'>, <class 'object'>)
# print(set.__mro__)
# 
# # string
# # <class 'str'>
# print(str)
# # str
# print(str.__name__)
# # (<class 'str'>, <class 'object'>)
# print(str.__mro__)


# what is it?
# print(type(x))
# what attributes/methods does it have?
# print(dir(x))
# what's the documentation?
# help(x)



# print(type(1.5))
# print(type(False))
# print(type(None))
# print(type([]))
# print(type({}))
# print(type("asd"))

# print(type((1,2)))
# print(type(range(10)))


# <class 'list'>
# <class 'type'>
# []
# <class 'list'>
# print(list)
# print(type(list))
# print(list())
# print(type(list()))

# print(int.__name__)


# # a type object
# print(int)
# # a type object (the metaclass)
# print(type)
# # -> type
# print(type(int))
# # -> its tp_dict
# print(int.__dict__)
# # -> a slot wrapper (a descriptor wrapping tp_getattro)
# print(int.__getattribute__)
# # -> True, the root
# print(type(type) is type)



# import builtins
# import random as asd
# 
# print(builtins)
# print(asd)
# 
# print(asd.random())
# 
# print()

# x = 0x80
# print(x)

# print(float(False))


# a = [1,2]
# b = [3,4]
# 
# c = a + b
# print(c)




# print("---- list multiply -----")
# print([1] * 3)
# print([1, 2] * -3)

# a = [1,2,3]

# q,w,e = (*a)

# b = [(*a)]

# x = *a

# # TODO:!!!
# a, *b, c = [1, 2, 3, 4, 5]
# # TODO: What about this? THERE IS A DIFFERENCE, yes:
# # a, *(b, c), d = [1, 2, 3, 4]
# # a, (b, c), d = [1, 2, 3, 4]
# print(a)
# print(b)
# print(c)


# TODO: Add to tests:
# a = [1, 2, 3]
# b = [4, 5, 6]
# 
# # Use the unpacking operator * to merge the two lists into one
# c = [*a, *b]
# print(c)


# TODO: Add to tests:
# def func(a, b, c, d, e, f):
#     print(a, b, c, d, e, f)
#  
#  
# x = [1,2,3]
# y = [*x]
# print("printing y:", y)
# z = {*x}
# print("printing z:", z)
# 
# func(1, *x, 1, 2)






# lst = [0, 0, 0, 0]
# one = 1
# three = 3
# lst[one:three] = other = [8, 9]
# print(lst, other)               # [0, 8, 9, 0] [8, 9]


# a = b = c = 9
# 
# print(a, b, c)

# 1 2 3
# 1 2 3 4
# a b c

# (a, b), c = (1, 2), 3
# print(a, b, c)          # 1 2 3
# 
# a, (b, (c, d)) = 1, (2, (3))
# print(a, b, c, d)       # 1 2 3 4
# 
# [x, [y, z]] = "a", "bc"
# print(x, y, z)          # a b c



# fruits = ("apple", "banana", "cherry")
# # fruits = 1
# 
# [green, yellow, red] = fruits
# 
# print(green)
# print(yellow)
# print(red)
# 
# 
# pairs = [("a", 1), ("b", 2), ("c", 3)]
# 
# for k, v in pairs:
#     print(k, v)

# s = {1,2,3}

# pairs = [["a", 1], {"b", 2}, ("c", 3)]
# # pairs = [["a"], {"b", 2}, ("c", 3)]
# 
# for k, v in pairs:
#     print(k, v)



# pairs = [[1,2,3], {"b", 2,3}, ("c", 3,3)]
# 
# for k, v in pairs:
#     print(k, v)





# a = 1
# print(not (a == a))
# f1 = False
# f2 = False
# f3 = False
# f4 = False
# t1 = True
# t2 = "asd"
# 
# print(f1 or f2 or f3 or f4)

# x = 5
# y = 0
# if x and y:
#     print("here")
    
    
# else:
#     print("else")
    
# print("asd" or "")

# x = True
# y = 0
# if x and y:
#     print("x and y true FAIL")
# else:
#     print("x and y false ok")
    
# print(1 + 2)

# def b():
#     print("bran!")
#     return True
# 
# a1 = True
# a2 = False
# 
# print(a2 or a1 or a2 or a2 or b())


# x = zip([1,2], [1,2,3], strict=0)
# 
# for i in x:
#     print(i)

# def myfunc():
#     pass

# <function myfunc at 0x1012571f0>
# <built-in function len>



# print(dict)
# del dict
# dict = getattr(builtins, "dict")
# print(dict)

# print(myfunc)
# print(len)

# print(getattr(builtins, "len"))

# del len

# print(getattr(builtins, "len"))

# print(len([1]))

# del len

# print(len([1]))


# ord(character="a")

# print(ord)

# import sys
# import builtins
# 
# # print(bool())
# 
# def mynewlen(x):
#     print("mynewlen")
# 
# # print(bool())
# 
# print(len([1]))
# 
# builtins.len = mynewlen
# 
# print(len([1]))
    
    
# print(sys.modules)
# print(builtins)

# import builtins
# # 97
# # 8364
# 
# print(builtins)
# print(builtins.__dict__)
# builtins.print("yaay!")

# print(pow(38, -1, mod=97))

# print(iter(None))



# TODO: Add these to tests:
# if "asd":
#     print("yay")
# 
# if "":
#     print("nay")
# 
# while "":
#     print("nay")
    




# n = 10
# t = type(n)
# print(type(t))
# print(pow(2, 2))

# str = "asd"
# 
# if str:
#     print("yay")
#     
# print(len(""))
# 
# if "":
#     print("naay")
#     
#     
# while([]):
#     print("oooh")


# print(type(id(n)))

# px = 1
# print(__name__)
# 
# # print(__name__)
# print(mymodule.__name__)
# print(mymodule.__file__)
# print(mymodule.__dict__)
# print(mymodule)
# 
# mymodule.__name__ = "renamed lol"
# mymodule.__file__ = "rewrote path lol"
# 
# print(mymodule.__name__)
# print(mymodule.__file__)
# print(mymodule)

# def func(n = 5):
#     print("func!")
#     x = 5
#     print(x)
#     
# func.myattr = "func attr! yay!!"
# print(func.__name__)
# 
# print(func.__dict__)

# print(func)
# print(func.__dict__)
# print(func.__defaults__)
# print(func.__qualname__)
# # print(func.__code__)
# print(func.__name__)
# print(func.__kwdefaults__)
# print(func.__module__)
# # print(func.__doc__)

# mymodule ran!!
# mymodule
# /Users/valzalan/Projects/python-compiler/PythonCompiler/Input/mymodule.py
# <module 'mymodule' from '/Users/valzalan/Projects/python-compiler/PythonCompiler/Input/mymodule.py'>
# renamed lol
# rewrote path lol
# <module 'mymodule' from '/Users/valzalan/Projects/python-compiler/PythonCompiler/Input/mymodule.py'>





# print(mymodule.__path__)
# print(mymodule.__name__)
# print(mymodule.__dict__)


# mymodule.myfunc()

# print(mymodule.__name__)

# print("program.py ran! yayy")

# print(mymodule)
# print(type(mymodule))
# print(mymodule.myfunc)

# mymodule.myfunc()



# print(mymodule)
# print(type(mymodule))
# print(type(mymodule.myfunc))
# print(mymodule.myfunc)


#TODO: Add to error test cases later:
# def f(a, /):
#     print("my f func")
#     print(a)
# f(a=5)


# def join(self, ab=None, pq=None, rs=None):
    
# '-'.join(__iterable='Python')
# 
# print(''.isspace())
# # False
# print(' '.isspace())
# # True
# print('asd'.isspace())
# # False
# print('\t\n'.isspace()) # TAB and BREAK LINE
# # True
# print('\u3000'.isspace()) # IDEOGRAPHIC SPACE
# True



# print('-'.join('Python'))

# print(type("asd"))


# print(', '.join(['spam', 'spam', 'spam']))
# 'spam, spam, spam'
# print('-'.join('Python'))
# 'P-y-t-h-o-n'



# x = 'asd'
# print(x)
# x1 = "asd"
# print(x1)


# print("implicit" "join")




# Parser test cases for slicings:
# a[x]        # index          -> not a Slice
# a[x:y]      # Slice(x, y, null)
# a[:y]       # Slice(null, y, null)
# a[x:]       # Slice(x, null, null)
# a[:]        # Slice(null, null, null)
# a[::]       # Slice(null, null, null)
# a[x:y:z]    # Slice(x, y, z)
# a[::z]      # Slice(null, null, z)
# a[]         # SyntaxError
# None = 3

# print(slice(1, 10))

# print(type(slice(1, 10)))

# x = 1
# type(x)


# a = [None]
# if None in a:
#     print("None in a!!")
# else:
#     print("failed")
#     

# x = 123123123
# 
# if x is 123123123:
#     print("hmmm")
    
# if x:
#     print("ohno")
# else:
#     print("yay")
#     
#     
# print(x is not None)


# square each number
# print({x: x * x for x in range(5)})

# with a filter
# print({x: x * x for x in range(10) if x % 2 == 0})

# TODO: .items() is not implemented yet!
# invert a dict (swap keys and values)
# print({v: k for k, v in {"a": 1, "b": 2}.items()})

# TODO: Tuple for target is not implemented yet!
# build from two sequences
# print({k: v for k, v in zip(["a", "b"], [1, 2])})

# TODO: Tuple hashing is not yet implemented!!
# multiple fors
# print({(x, y): x * y for x in range(3) for y in range(3)})


# print([x for x in range(5)])

# result == [1, 2, 3, 4, 5]


# [x for x in xs if x > 0]

# a = [2, 3, 4, 5]
# res = []
# for val in a:
#     res.append(val ** 2)
# print(res)


#TODO: !!!
# //////////
# matrix = [[1, 2], [3, 4]]
# newrow = [0, 0]
# 
# for newrow[0], newrow[1] in matrix:   # subscript targets in a tuple
#     print(newrow)
# ////////


# longDict = {"1" : 1, "2" : 2, "3" : 3, "4" : 4, "5" : 5, "6" : 6, "7" : 7}
# 
# print(longDict)

# def func(a,b,c,d,e):
#     print(a,b,c,d,e)
# 
# func(a=1,b=2,c=3,d=4,e=5)

# def func1(**kwargs):
#     print(kwargs)
# 
# func1(key1 = 1, key2 = 2)
# 
# def func2(*args, **kwargs):
#     print(args)
#     print(kwargs)
# 
# func2(1, 2, key1 = 3, key2 = 4)

# def func(a, b, /, c, d):
#     print("func:", a, b, c, d)
# 
# 
# func(1,2,3,4)
# func(1, 2, d = 4, c = 3)


# def argsFunc(a, *args, b):
#     print(a)
#     print(args)
#     
# argsFunc(1, 2, 2, 3, 4)


# class A:
#     def hello(self):
#         print("A.hello")
# 
# class B(A):
#     def hello(self):
#         print("B.hello")
#         super(B, self).hello()
# 
# class C(A):
#     def hello(self):
#         print("C.hello")
#         super(C, self).hello()
# 
# class D(B, C):
#     def hello(self):
#         print("D.hello")
#         super(D, self).hello()
# 
# print(D.__bases__)
# print(D.__mro__)
# 
# D().hello()

# d = D()

# (<class '__main__.B'>, <class '__main__.C'>)
# (<class '__main__.D'>, <class '__main__.B'>, <class '__main__.C'>, <class '__main__.A'>, <class 'object'>)
# D.hello


# sup = super(D, d)
# print(sup)
# st = type(sup)
# print(st)


# D.hello
# B.hello
# C.hello
# A.hello

# print(D.__mro__)
# 
# print(super(D, d))

# (D, B, C, A, object)


# class A:
#     def hello(self):
#         print("A.hello")
# 
# print(A)


# if "asd" in fruits:
#     print("yes")



# TODO: Add to tests when comprehensions implemented:!!!
# def capturedLoopVar():
#     funcs = []
#     for i in range(3):
#         def f():
#             return i      # f captures the loop variable i
#         funcs.append(f)
#     return funcs
# 
# print([g() for g in capturedLoopVar()])   # [2, 2, 2], not [0, 1, 2]


# def func():
#     def innerFunc():
#         nonlocal x
#         x += 1
# 
#     x = 0
#     innerFunc()
#     print(x)
# 
# func()

# def basicClosureOuter():
#     def basicClosureInner():
#         print(y)
#     y = 1
#     basicClosureInner()
# 
# basicClosureOuter()


# Captured parameter test example:
# def capturedParamOuter(x):
#     def capturedParamInner():
#         print(x)
#     capturedParamInner()
# capturedParamOuter(5)


# print("There is no lexical class scope, closures work, general call case:")
# def outer():
#     x = 11
#     class C:
#         x = 22
#         def method(self):
#             return x
#     return C
# 
# print(outer()().method())



# def nestedFuncAndClass():
#     class NestedClass:
#         x = 567
# 
#         def NestedClassFunc(self):
#             print(self.x)
#             print("NestedClassFunc ran")
# 
#     p = NestedClass()
#     p.NestedClassFunc()
# 
# nestedFuncAndClass()

# class MC:
#     x = 10
#     
#     def print(self):
#         print(self.x)
# 
# mc = MC()
# mc.print()

# class MyClass:
#     x = 10
# 
#     def ifunc(self):
# 
#         class IMyClass:
#             x = 7
# 
#         p = IMyClass()
#         print(p.x)
# 
# p = MyClass()
# print(p.x)
# p.ifunc()


# print(set.__dict__)

# class MyBaseClass:
#     def __init__(self):
#         print("MyBaseClass__init__")
#         # super().__init__()
#         self.a = 1
# 
# class MyClass(MyBaseClass):
#     def __init__(self):
#         print("MyClass__init__")
#         super(MyClass, self).__init__()
#         self.b = 2
# 
# p = MyClass()
# print(p.a)
# print(p.b)




# TODO:!!!
# print("----- Comparisons (as values) -----")
# print(1 == 1)
# print(1 != 2)
# print(3 < 5)
# print(5 <= 5)
# print(9 > 2)
# print(2 >= 7)




# class MyClass:
#     x = 1
#     
#     def __init__(self):
#         print("__init__ ran!")
#         self.y = 2
#         self.z = 3
#     
#     def greet(self):
#         self.y = 9
#         print("MyClass greet!")
# 
# p = MyClass()
# print(p.x, p.y, p.z)
# p.greet()
# print(p.x, p.y, p.z)

# def MyClass(n1, n2, n3, n4, n5):
#     print(n1, n2, n3, n4, n5)
#     
# MyClass(1,2,3,4,5)
# x = MyClass
# x(1,2,3,4,5)
# 
# def retfunc():
#     return 3
# 
# rf = retfunc
# r = rf()
# print(r)


# p.greet()


# def func(x):
#     class InnerClass:
#         def greet(self):
#             print("InnerClass greet!")
#
#     def innerFunc():
#         print("innerFunc")
#
#     if x == 1:
#         return InnerClass
#     if x == 2:
#         return innerFunc
#
# y = func(2)
# z = y()




# z.greet()
# y.greet()

# def func():
#     print("func")
#
#     # inner()
#     def inner():
#         print("func_inner")
#
#     inner()
#
# func()
#
# def func():
#     print("func2")
#
# func()


# def func():
#     global MyClass
#     class MyClass:
#         myprop = 15
#
#         def mfunc(self):
#             class InnerClass:
#                 innerProp = 22
#
#     MyClass = MyClass
#
#     print(MyClass.myprop)
#
# class MyClass:
#     myprop = 10
#
# func()
#
# x = 8
#
# p = MyClass()
# print(p.myprop)

# x = 0
# y = 0
# print("lololl")
# def func():
#     # global x, y
#     x += 1
#     y += 1
#
# print(x, y)
# func()
# print(x, y)
# func()
# print(x, y)



# This shouldn't compile, throw syntax error
# x = 10
# print("I should not be printed")
# def func():
#     x = 5
#     y = 3
#     global x, y
#
# func()
# print(x)



# def func():
#     # TODO: What if the global already exists???
#     # TODO: What if we have a local with the same name? That would be returned in later calls!
#     y = 99
#     print(y)
#     global x, y
#     x = 7
#     y = 5
#
# # global x
# # x = 9
# # print(x)
# x = 11
# print("before func")
# func()
# print(x, y)

# x = 1
# y = 2
# def func():
#     global x, y
#     x = 7
#     y = 5
#
# print(x, y)
# func()
# print(x, y)

# def func():
#     print("lololol")
#
# x = [1,2]
# x.__setattr__("append", func)
# # x.append = func
# x.append(3)
# print(x)

# def func():
#     print("func")


# x = [1,2]
# print(x)
# x.append(3)
# print(x)


# print("top level script")
# print(globals())
# print(locals())
#
# print(p.a)
# print(p.b)

# print(p.a)


# print("hello")
# print(p.__dict__)


# print(p.cBaseA)
# print(p.ca)
# print(p.baseA)
# print(p.a)

# Multiple inheritance example:
# class MyBaseClass:
#     def __init__(self):
#         super().__init__()
#         self.baseA = 1
#
# class MyBaseClass2:
#     def __init__(self):
#         super().__init__()
#         self.baseB = 2
#
# class MyClass(MyBaseClass, MyBaseClass2):
#     def __init__(self):
#         super().__init__()
#         self.a = 3
#
# p = MyClass()
# print(p.baseA)
# print(p.baseB)
# print(p.a)

# s = {1}
# print(s)
# s.add(2)
# print(s)
# s.remove(1)
# print(s)

# print(type(x))
# print(type(list))


# print(list.__dict__)
# print(x.__dict__)
# x.myattr = func
# x.myattr()



# TODO:!!!
# x = [1,2]
# #This returns the builtin method
# list.__getattribute__(x, "append")
# #This one also returns the builtin method
# x.__getattribute__("append")
# #THIS ONE ALSO????
# app = object.__getattribute__(x, "append")
# app(3)
# # x.append(3)
# print(x)

# class MyClass:
#     # x = 9
#     # def __init__(self, value):
#     #     self.x = value
#
#     def greet(self):
#         print("hello there")
#         # print(self.x)
#
# def newGreet(self):
#     print("new greet")
#
# n = 2
# x = type(n)
# print(x)
# print(type(x))

# p = MyClass()
# p.greet()
# # Class method reassign
# MyClass.greet = newGreet
# p.greet()


# Instance method reassign
# p.greet = newGreet
# p.greet()

# x = 9
#
# print(type(x))
# print(type(p))
# print(type(MyClass))
# print(type(p.greet))
# print(type(newGreet))



# p.print()

# p.print()
# print(p.x)

# TODO:!!!
# x = [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20]
# for i in x:
#     print(i)

# TODO:!!!
# def func(a,b,c,d,e,f,g,h,i,j):
#     return a+b+c+d+e+f+g+h+i+j
#
# x = func(1,2,3,4,5,6,7,8,9,10)
# print(x)


# /////////// !Late binding! example ///////////
# Python resolves names at runtime, but it scopes them lexically!
# Late binding, static (lexical) scoping
# def func():
#     print(myvar)
#
# func()
# myvar = 13
# func()
# //////////////////////////////////


# class MyClass:
#     # name = ""
#     def __init__(self, value):
#         print("First MyClass")
#         self.x = value
#
#     # def greet(self):
#     #     print("hello there")
# print("1. func call")
# myvar = 13
# func()
#
# def MyClass(n):
#     print("func!", n)
#     return n
#
# print("2. func call")
# func()
#
# class MyClass:
#     def __init__(self, value):
#         print("Second MyClass")
#         self.x = value / 2
#
# print("3. func call")
# func()

# ///////////////////////////////////////////////////