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

# UNCOMMENT THIS SECTION FOR GLOBALS WORK
# ////////////////////////////////////////
def func():
    print("func")
    # print(globals())
    # It has to be .data because we need the address here!
    # Can it be stack walking? yes it can they can live on the stack,
    # But if they live on the stack, how do we tell if it has a value or not and we need to crash?
    # we can put 0 on the stack as well it doesn't need to be .data
    # Storing them in .data might actually make sense, but do it on the stack now so we get some more xp points

    # So we check if it's 0, and if it's 0 we emit a call to an error handler with this message maybe? NameError: name 'x' is not defined
    # WHAT IF, we just go the lazy route now, and jest fetch them from the globals dict, call it a day, optimize it later?
    # We already call a bunch of runtime functions for variables, shouldn't make much of a difference
    # print(i)
    # for i in range(10):
    #     print(i)
    print(globals())
    print(i)
    print(x)

print("main")
# print(x)
# func()
x = 5
# i = 2
for i in range(10):
    print(i)

print(globals())

func()

x = 8
func()
# print(globals())
# ////////////////////////////////////////



# TODO: After we implement globals:
# class MyBaseClass:
#     def __init__(self):
#         # super().__init__()
#         self.a = 1
#
# class MyClass(MyBaseClass):
#     def __init__(self):
#         print("MyClass__init__")
#         print(globals())
#         print(locals())
#         super(MyClass, self).__init__()
#         self.b = 2
#
# p = MyClass()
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

# TODO: !!!
# a = "loop"
# print(a[1])
# str = "stringy"
# TODO: !!!
# a = 0
# b = "stringystring"[0]
# x = "stringy"[2]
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