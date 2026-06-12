

# SyntaxError: no binding for nonlocal 'x' found
# def func():
#     nonlocal x

# SyntaxError: name 'x' is assigned to before nonlocal declaration
# def func():
#     def innerFunc():
#         x = 1
#         nonlocal x
#   x = 0


# def printGlobal():
#     print(x)
#
# x = 5
# printGlobal()
# x = 8
# printGlobal()
#
# print("should not override globals:")
# x = 1
# y = 2
# def func():
#     # global x, y
#     x = 7
#     y = 5
#
#
# print(x, y)
# func()
# print(x, y)
#
# print("Modify globals inside function:")
#
# def func():
#     global mglobal1, mglobal2
#     mglobal1 += 1
#     mglobal2 += 1
#
# mglobal1 = 0
# mglobal2 = 0
# print(mglobal1, mglobal2)
# func()
# print(mglobal1, mglobal2)
# func()
# print(mglobal1, mglobal2)
#
# print("global statement for function:")
# def func1():
#     print("func1")
#
# def func2():
#     global func1
#     def func1():
#         print("innerFunc1")
#
#     func1()
#
# func1()
# func2()
# func1()
#
# print("add new global inside function:")
# def func():
#     global newGlobal
#     newGlobal = 3
#
# func()
# print(newGlobal)
#
# print("nonlocals:")
#
# def func():
#     def innerFunc():
#         nonlocal x, y
#         x += 1
#         y += 1
#
#     x = 0
#     y = 0
#     innerFunc()
#     print(x, y)
#     innerFunc()
#     print(x, y)
#
# func()