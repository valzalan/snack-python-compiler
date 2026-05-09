
class MyClass:
    x = 9
    # def __init__(self, value):
    #     # NOTE: This is an instance attribute!
    #     self.x = value
    # def greet(self):
    #     print("hello there")

    # TODO!!!:
    # def print(self):
    #     print(self.x)


p = MyClass()
# TODO:!!!
# p.print()
print(p.x)


# x = [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20]

# def func(a,b,c,d,e,f,g,h,i,j):
#     return a+b+c+d+e+f+g+h+i+j
#
# x = func(1,2,3,4,5,6,7,8,9,10)
# print(x)

# x = [1,2,3,4,5,6,7,8,9,10,11,12]
#
# for i in x:
#     print(i)

# x = "strExample"
# y = 2
#
# print(x, y)

# x = [1,2]
# x.append(3)
#
# print(x)

# /////////// Dynamic dispatch example ///////////
# def func():
#     p = MyClass(20)
#     print("class!", p.x)
#
# class MyClass:
#     # NOTE: These are class attributes!
#     # name = ""
#     def __init__(self, value):
#         # NOTE: This is an instance attribute!
#         self.x = value
#
#     # def greet(self):
#     #     print("hello there")
# def MyClass(n):
#     print("func!", n)
#     return n
#
# func()
#
# class MyClass:
#
#     def __init__(self, value):
#         self.x = value / 2
#
# func()

# ///////////////////////////////////////////////////


# def func2():
#     return 3.3
#
# print(func2())


# mylist = [[1,1],(2,2),(3,3),(3,4)]
# d = dict(mylist)
# print(d)

# x = set(mylist)
# print(x)

# myset = {1,2,3,4}
# myset.add(5)
# for i in myset:
#     print(i)

# print(len(myset))

# mydict = {1:1,"k2":2,False:3}
# print(mydict)


# print(mydict)

# mydict.get()


# mydict["key5"] = 9
#
# # {'key1': 'strVal', 'key2': 2, 'key3': 3.3, 'key4': True}
# print(mydict)


# print(mydict["key1"])
# mydict["key1"] = 11
# print(mydict["key1"])
#
# x = [1]
# y = x[0]
# print(y)

# print(mydict["key1"])
# print(mydict["key2"])
# print(mydict["key3"])
# print(mydict["key4"])

# arr = []
# print(len(arr))
# arr.append(1)
# print(arr[0])
# print(len(arr))

# b1 = "asd"
# print(b1)
# b2 = True * 2
# print(b2)
# x = b1 * b2
# print(x)

# s1 = 1
# s2 = "a"
# x = s1 + s2
# print(x)

# TODO: Check this as well!
# num = 2.3
# b = True
# x = b + num
# print(x)


# x = [1,2.2,True,4,5]
# y = sum(x)
# print(y)

# TODO: segfaults: (works with 2 elements)
# x = [1]
# y = x[0]
# print(x[0])
#
# TODO: This one also segfaults:
# x = [1]
# print(any(x))



# x = "asd"
# y = abs(x)



# for i in x:
#     print(i)

# list1 = [0,1,2]
# list2 = [3,4,5]
#
# for i in zip(list1, list2):
#     print(i)

# for i in zip(list1, list2):
#     print(i)


# /////////////////////////////////////////////////

# def step(n, extra):
#     if n % 2 == 0:
#         return n // 2
#     else:
#         if extra:
#             return (3 * n + 1) // 2
#         else:
#             return (3 * n + 1)
#
# def main():
#     print("main")
#     N = 10000000
#     K = 17
#     bmask = 2**K - 1
#
#     # Initialize lookup_multistep manually
#     lookup_multistep = []
#     for i in range(2**K):
#         # print("1. loop")
#         lookup_multistep.append(i)
#
#     # REWRITTEN: Replacing "lookup_c = [0] * len(lookup_multistep)"
#     lookup_c = []
#     for i in range(len(lookup_multistep)):
#         # print("2. loop")
#         lookup_c.append(0)
#
#     print("after rewrite")
#
#     # Perform K steps in one
#     for k in range(K):
#         # print("3. loop")
#         new_lookup_c = []
#         for i in range(len(lookup_multistep)):
#             # print("4. loop")
#             val_i = lookup_multistep[i]
#             val_c = lookup_c[i]
#             new_lookup_c.append(val_c + (val_i % 2))
#         lookup_c = new_lookup_c
#
#         new_multistep = []
#         for i in lookup_multistep:
#             # print("5. loop")
#             new_multistep.append(step(i, True))
#         lookup_multistep = new_multistep
#
#     lookup_pow = []
#     for c in range(K + 1):
#         # print("6. loop")
#         lookup_pow.append(3**c)
#
#     # REWRITTEN: Also replacing the other multiplication "lookup_tail = [0] * (2**K)"
#     lookup_tail = []
#     for _ in range(2**K):
#         # print("7. loop")
#         lookup_tail.append(0)
#
#     for n in range(1, 2**K):
#         # print("8. loop")
#         current_n = n
#         steps = 0
#         while current_n != 1:
#             # print("1. while loop")
#             current_n = step(current_n, False)
#             steps += 1
#         lookup_tail[n] = steps
#
#     print('1 2')
#
#     delay_record = 0
#     rest9 = 1
#     for n in range(2, N):
#         print("9. loop")
#         rest9 += 1
#         if rest9 == 9:
#             rest9 = 0
#
#         if rest9 == 2 or rest9 == 4 or rest9 == 5 or rest9 == 8:
#             continue
#
#         if n & 7 == 5:
#             continue
#
#         orign = n
#         current_val = n
#         steps = 0
#
#         while current_val > bmask:
#             print("2. while loop")
#             a = current_val >> K
#             b = current_val & bmask
#
#             c = lookup_c[b]
#             d = lookup_multistep[b]
#
#             steps += 2*c + (K-c)
#             current_val = a * lookup_pow[c] + d
#
#         steps += lookup_tail[current_val]
#
#         if steps > delay_record:
#             delay_record = steps
#             print(delay_record, orign)
#
# main()

# /////////////////////////////////////////////////

# TODO: add to tests?
# arr = [1,2,3]
# # x = arr[arr[1]]
# # print(x)
# # x = arr[arr[0]]
# # print(x)
#
# i = 1
# print(arr[i])
# print(arr[2 + i])


# x = range(0, 10, 1)

# arr = [1,2,3.3,True,5]
# for i in range(True):
#     print(i)

# print("string", 1, 2.2, False, True)

# TODO:
# for i in range(10):
#     print(i)


# x = range(10)
# print(x)

# def func(n):
#     if n == 1:
#         return 9
#     if n == 2:
#         return 3.3
#     if n == 3:
#         return False
#     if n == 4:
#         return "func4"
#
# print(func(1))
# print(func(2))
# print(func(3))
# print(func(4))


# x = 2
# y = 2
# if x >= y:
#     print("true")
# else:
#     print("false")

# x = -0.0
# if x:
#     print("FAIL: -0.0 true")
# else:
#     print("-0.0 false")

# a = True
# x = not a
# print("not True:")
# print(x)
#
# a = False
# x = not a
# print("not False:")
# print(x)


# b = not True
# print(b)

# -127
# 320
# -1


# a = 2
# b = 4
# c = 3.3
# x = (a * b * 2 * c * 5.8 - c + 2.2) / b / 2
# print(x)

# 38.14249999999999


# a = 2
# x = a + 3
# print(x)

# 285.43999999999994

# x = 1
# y = 2
# a = x + y
# print("int add:")
# print(a)
#
# x = 1.1
# y = 2.2
# a = x + y
# print("float add:")
# print(a)
#
# x = 1
# y = 2.2
# a = x + y
# print("int, float add:")
# print(a)
#
# x = 1.1
# y = 2
# a = x + y
# print("float, int add:")
# print(a)
#
# x = 5
# y = 3
# a = x - y
# print("int sub:")
# print(a)
#
# x = 5.5
# y = 3.3
# a = x - y
# print("float sub:")
# print(a)
#
# x = 5
# y = 3.3
# a = x - y
# print("int, float sub:")
# print(a)
#
# x = 5.5
# y = 3
# a = x - y
# print("float, int sub:")
# print(a)
#
# x = 2
# y = 4
# a = x * y
# print("int mult:")
# print(a)
#
# x = 2.2
# y = 4.4
# a = x * y
# print("float mult:")
# print(a)
#
# x = 2
# y = 4.4
# a = x * y
# print("int, float mult:")
# print(a)
#
# x = 2.2
# y = 4
# a = x * y
# print("float, int mult:")
# print(a)
#
# x = 4
# y = 2
# a = x / y
# print("int div:")
# print(a)
#
#
# x = 4.4
# y = 2.2
# a = x / y
# print("float div:")
# print(a)
#
# x = 4
# y = 2.2
# a = x / y
# print("int, float div:")
# print(a)
#
# x = 4.4
# y = 2
# a = x / y
# print("float, int div:")
# print(a)
#
# a = 2
# c = 4.7
# d = 9
# x = d / a * c / d
# print("d / a * c / d:")
# print(x)
#
# n = 4
# x = (n * (n + 1) / 2) * (2 * n + 1) / 3
# print("(n * (n + 1) / 2) * (2 * n + 1) / 3:")
# print(x)


# x = 10
# if True:
#     x = 3.3
# else:
#     print("var else")

# "x" is a global variable in this case. It is a special case, not a simple outer scope case.
# def func():
#     print(x)

# def func2():
#     x = 8
#     func()

# a = 9
# x = -a
# print("negate int:")
# print(x)

# def func(a, b):
#     x = a + b
#     print(x)

# n1 = 1
# n2 = 2

# func(1, 2)

# func(1.1, 2.2)


# def func1():
#     return 1
#
# def func2():
#     return 2
#
# a = func1()
# b = func2()
# c = a + b
# print(c)

# print("negate float:")
# print(x)

# a = -7.9
# x = -a
# print("negate negative float:")
# print(x)

# def func():
#     def func2():
#         print("func2")
#
#     print("func")
#     func2()
#
# func()



# def compound_interest(principal, rate, time):
#     x = 1 + rate / 100
#     y = x ** time
#     amount = principal * y
#     ci = amount - principal
#     print(ci)
#
# compound_interest(10000, 10, 5)

# def fib(n):
#     num1 = 0
#     num2 = 1
#     next_number = num2
#     count = 1
#
#     while count <= n:
#         print(next_number)
#         count += 1
#         num1, num2 = num2, next_number
#         next_number = num1 + num2
#
# fib(30)

# ---------- Factorial ----------
# Result for num=6: 720
# def factorial(num):
#     f = 1
#     for i in range(1, num + 1):
#         f *= i
#     print("The factorial of", num, "is", f)
#
# factorial(6)

# def func2(n1):
#     res = n1 + 1
#     return res
#
# def func3(n1, n2):
#     res = func2(n1) + n2
#     return res
#
# print("nested function calls to check proper stack frames:")
# print(func3(1, 1))


# for i in range(10, 1, -1):
#     print(i)

# print("for i in range(-10, 0):")
# for i in range(-10, 0):
#     print(i)

# print("for i in range(0, 5, 2):")
# for i in range(0, 5, 2):
#     print(i)
#
# print("for i in range(7, 0, -1):")
# for i in range(7, 0, -1):
#     print(i)
#
# print("for i in range(0, 10) SKIP 5:")
# for i in range(0, 10):
#     if i == 5:
#         continue
#     print(i)
#
# print("for i in range(0, 10) BREAK 3:")
# for i in range(0, 10):
#     if i == 3:
#         break
#     print(i)




# a = 2
# b = 4
# x = a ** b
# print("int pow:")
# print(x)

# def func(n):
#     z = 10
#     x = 0
#     y = 1
#     while x < n:
#         z = x * 2 + y
#         x = x + 1
#         y = x + z
#     return y
#
# func(10)


# EXAMPLE SCRIPT
# arr = [5.5, 6, 7.7, 8]
# 
# print(arr[0])
# print(arr[1])
# print(arr[2])
# print(arr[3])
# arr1 = [2]

# x = 1.1
# x = 5
# print(x)

# x = 1
# y = 1
# if x < 2:
#     y = 3
# else:
#     y = 4
#

# def func(x, y):
#     return x + y
#
# n = func(2, 3)
# print(n)

# print("----- Printing -----")
# print("hi")
# print(1)
# print(1.1)
# print(True)
# print(False)
# print(3 + 2 * 4 - 1)

# x = 10
# y = True
# while y:
#     print(x)
#     x = x - 1
#     if x == 3:
#         y = False

# x = 0
# while x < 10:
#     x = x + 1
#     if x == 5:
#         break
#     print(x)

# x = 1.1
# if x > 1:
#     x = 4.4
# else:
#     x = 9.9
# print(x)

# x = False
# y = True
# if x:
#     print("var false")
# elif y:
#     print("var elif true")
# else:
#     print("var else")

# const true
# else const false
# var true
# var elif true
# 7
# 9

# if True:
#     print("const true")
#
# if False:
#     print("const false")
# else:
#     print("else const false")

# x = True
# if x:
#     print("var true")
#
# x = False
# y = True
# if x:
#     print("var false")
# elif y:
#     print("var elif true")
# else:
#     print("var else")
#
# x = 2
# y = 1
# if x < y:
#     x = 3
# elif x == y:
#     x = 5
# else:
#     x = 7
# y = 9
# print(x)
# print(y)


# print(x)
# print(y)

# for i in range(0, 7):
#     print(i)

# n1 = 1
# n2 = 2
# n3 = 3
# n4 = 4
# n5 = 5
# n6 = 6
# n7 = 7
#
# x = n1 + n2 + n3 + n4 + n5 + n6 + n7
# print(x)

#
# x = 1.1
# while x < 9.9:
#     x = x + 1.1
#     print(x)




# x = False
# y = True
# if x:
#     print("var false")
# elif y:
#     if True:
#         print("innerIftrue")
#     elif False:
#         print("innerElifFalse")
#     else:
#         print("innerElse")
#     print("var elif true")
# else:
#     print("var else")
#
# print("after")

# print("----- For loops -----")
#
# print("for i in range(-10, 0):")
# for i in range(-10, 0):
#     print(i)
#
# print("for i in range(0, 5, 2):")
# for i in range(0, 5, 2):
#     print(i)
#
# print("for i in range(7, 0, -1):")
# for i in range(7, 0, -1):
#     print(i)
#
# print("for i in range(0, 10) SKIP 5:")
# for i in range(0, 10):
#     if i == 5:
#         continue
#     print(i)
#
# print("for i in range(0, 10) BREAK 3:")
# for i in range(0, 10):
#     if i == 3:
#         break
#     print(i)
#
# print("----- While loops -----")
#
# x = 1
# while x < 5:
#     print(x)
#     x = x + 1

# def factorial(num):
#     f = 1
#     for i in range(1, num + 1):
#         f *= i
#     print("The factorial of", num, "is", f)
#
# factorial(6)

# print("fib(30):")
# def fib(n):
#     num1 = 0
#     num2 = 1
#     next_number = num2
#     count = 1
#
#     while count <= n:
#         print(next_number)
#         count += 1
#         num1, num2 = num2, next_number
#         next_number = num1 + num2
#
# fib(30)
# print("fib finished")

# arr = [0, 0, 0]
# # i = 1
# # arr[0] = 1
# # x = arr1[0]
# x = 0
# arr[x] = 1
# x = 1
# arr[x] = 2
# x = 2
# arr[x] = 3
#
# # TODO: !!!
# x = 0
# arr[x] = True
# x = 1
# arr[x] = False
# x = 2
# arr[x] = True
# # arr[2] = True
#
# print(arr[0])
# print(arr[1])
# print(arr[2])

# print(arr[1])
# print(arr[2])
# 
# arr[2] = arr[1]
# 
# print(arr[2])

# arr[0] = 9
# arr[1] = 7.7
# arr[2] = False
# 
# print(arr[0])
# print(arr[1])
# print(arr[2])


# a = 1.1
# b = 1.1
# 
# if a <= b:
#     print("first")
# else:
#     print("second")

# TODO: !!!
# x = 3.300000
# if x != 3.3:
#     print("ajaj")
#     
# # TODO: !!!
# x = 1.1
# while x <= 5.5:
#     if x != 3.3:
#         print(x)
#     x = x + 1.1

# 
# x = 2
# arr[x] = 98
# print(arr[2])


# 6105.100000000006
# 6105.102539

# arr = [1, 2, 3, 4]
# print(arr[0])
# print(arr[1])
# print(arr[2])
# print(arr[3])
# 
# arr[0] = 5
# print(arr[0])
# arr[1] = 6
# print(arr[1])
# arr[-1] = 8
# print(arr[-1])
# arr[-2] = 7
# print(arr[-2])
# 
# arr[1 + 2] = 99
# print(arr[3])
# 
# x = 2
# arr[x] = 98
# print(arr[x])
# 
# n1 = 1
# n2 = 2
# n3 = 3
# arr2 = [n1, n2, n3]
# 
# print(arr2[0])
# print(arr2[1])
# print(arr2[2])

# y = x


# x[-4] = 11
# print(x[-4])

# print(x[0])
# x[0] = 9
# print(x[0])

# print("x[1]:")
# print(x[1])
# print("x[2]:")
# print(x[2])

# def factorial(num):
#     f = 1
#     for i in range(1, num + 1):
#         f *= i
#     print("The factorial of", num, "is", f)
# 
# factorial(6)

# x = [1, 2, 3, 4, 5]
# x = 1
# y = 0.0
# a = x or y
# print(a)

# 3
# 1
# 3
# 1.0

# x = 2
# x += 1
# print(x)
# y = 2
# x -= y
# print(x)
# z = 3
# x *= z
# print(x)
# x /= 3
# print(x)

# 13.489468760533386
# a = 2.2
# b = 3.3
# x = a ** b
# print(x)

# a = 8
# b = 2
# x = a ** b
# print(x)

# 
# print(3.4567)


# def fmod(x, y):
#     return x - int(x / y) * y

# a = 10.5
# b = 4.1
# x = a % b
# print(x)

# y = fmod(10.5, 4.1)
# print(y)



# #include <math.h> //for trunc()
# 
# double MyFmod(double x, double y) {
# return x - trunc(x / y) * y;
# }



# a = 1
# b = 3
# x = (-a + b) * -(b * b)
# print("(-a + b) * -(b * b):")
# print(x)
# n = 4
# b = -((n * (n + 1) / 2) * (2 * n + 1) / 3)
# print(b)


# ---------- Factorial ----------
# Result for num=6: 720
# def factorial(num):
#     f = 1
#     for i in range(1, num + 1):
#         f *= i
#     print("The factorial of", num, "is", f)
# 
# factorial(6)

# ---------- Fibonacci ----------

# def fib(n):
#     print(n)
#     num1 = 0
#     num2 = 1
#     next_number = num2
#     count = 1
#
#     while count <= n:
#         print(next_number)
#         count += 1
#         num1, num2 = num2, next_number
#         next_number = num1 + num2
#
# print("fib(30)")
# fib(30)

# RUN BENCHMARK
# def benchmark():
#     print("start")
#     for _ in range(0, 1000000):
#         fib(30)
#         # factorial(6)
#     print("end")

# benchmark()

# x = 4.1
# y = 2.2
# a = x % y
# print(a)

# list comp rewrite example
# 
# fruits = ["apple", "banana", "cherry", "kiwi", "mango"]
# newlist = [x for x in fruits if "a" in x]

# fruits = ["apple", "banana", "cherry", "kiwi", "mango"]
# newlist = []
# 
# for x in fruits:
#     if "a" in x:
#         newlist.append(x)



# num = 6
# 
# print("Multiplication Table of", num)
# for i in range(1, 11):
#     print(num,"X",i,"=",num * i)

# TODO: !!!
# a = "loop"
# print(a[1])

# TODO: !!!
# a = "left" + "right"
# a = "astring"
# b = "bstring"
# print(a)
# print(b)
# print(a + b)
# b = a
# print(b)

# b = "stringystring"[0]

# x = [11, 22, 33]
# y = x
# x[0] = 9
# print(y[0])

# def simple_interest(p,t,r):
#     print('The principal is', p)
#     print('The time period is', t)
#     print('The rate of interest is',r)
# 
#     si = (p * t * r)/100
# 
#     print('The Simple Interest is', si)
#     return si
# 
# # Driver code
# simple_interest(8, 6, 8)

# def compound_interest(principal, rate, time):
#     print("function body")
#     print(principal)
#     print(rate)
#     print(time)
#     x = 1 + rate / 100
#     print(x)
#     y = x ** time
#     print(y)
#     Amount = principal * y
#     print(Amount)
#     CI = Amount - principal
#     print("Compound interest is")
#     print(CI)
#
# compound_interest(10000, 10, 5)

# for i in range(0, 10):
#     if i == 5:
#         continue
#     print(i)

# n = 4
# sum = 0
# for i in range(1, n+1):
#     sum += i**2
# # 
# print("The sum of squares of first", n, "natural numbers is", sum)

# n = 4
# x = (n * (n + 1) / 2) * (2 * n + 1) / 3
# print(x)

# for i in range(-10, 0):
#     print(i)
#     
# print("next")
# 
# for i in range(0, 5, 2):
#     print(i)
# 
# print("next")
# 
# for i in range(7, 0, -1):
#     print(i)

# 1
# n = 4
# p = 2
# print(n**p)
# 1
# n = 1
# p = 0
# print(n ** p)
# # 1
# n = 1
# p = 1
# print(n ** p)
# # 1
# n = 1
# p = 2
# print(n ** p)
# # 2
# n = 2
# p = 1
# print(n ** p)
# # 4
# n = 2
# p = 2
# print(n ** p)
# # 8
# n = 2
# p = 3
# print(n ** p)

# #Printing
# print("----- Printing -----")
# print("hi")
# print(1)
# print(1.1)
# print(True)
# print(False)
# 
# #Variables
# 
# #Arithmetic
# print("----- Arithmetic -----")
# x = 1
# y = 2
# a = x + y
# print(a)
# 
# x = 5
# y = 3
# a = x - y
# print(a)
# 
# x = 2
# y = 4
# a = x * y
# print(a)
# 
# x = 4
# y = 2
# a = x / y
# print(a)
# 
# x = 9
# y = 2
# a = x % y
# print(a)
# 
# x = 4
# y = 2
# a = x ** y
# print(a)
# 
# #Conditionals
# print("----- Conditionals -----")

# if True:
#     print("const true")
# 
# if False:
#     print("const false")
# else:
#     print("else const false")
# 
# x = True
# if x:
#     print("var true")
# 
# x = False
# y = True
# if x:
#     print("var false")
# elif y:
#     print("var elif true")
# else:
#     print("var else")
# 
# 
# x = 0
# y = 1.1
# if 2 > y:
#     x = 8.8
# 
# print(x)
# 
# #Loops
# print("----- Loops -----")
# 

# for i in range(-10, 0):
#     print(i)

# x = -10
# y = 0
# # 
# for i in range(x * -1, y, -1):
#     print(i)

# for i in range(0, 5, 0):
#     print(i)

# for i in range(7, 0, -1):
#     print(i)
# 
# for i in range(0, 10):
#     if i == 5:
#         continue
#     print(i)


# for i in range(0, 10):
#     print(i)
#     if i == 3:
#         break

# x = +1

# if 1.1 > 5.1:
#     print("sad")
# else:
#     print("greater!!!")
#     
# if 1 < 5:
#     print("less!")
# else:
#     print("sad again")
    
# 1.1
# 2.2
# 3.3000000000000003
# 4.4

# x = 1.1
# while x < 5.1:
#     print(x)
#     x = x + 1.1


# x = 1
# while x < 5:
#     print(x)
#     x = x + 1

# def func2(n1):
#     x = n1 + 1
#     return x
# 
# def func(n1, n2):
#     x = func2(n1) + n2
#     return x
# 
# n = func(1, 1)
# print(n)

# AUG ASSIGNMENT TESTS, include /= in all tests

# "+=" | "-=" | "*=" | "@=" | "/=" | "//=" | "%=" | "**="
# | ">>=" | "<<=" | "&=" | "^=" | "|="

# x = 1
# y = 1.1
# 
# x += y
# print(x)


# Imm int only
# x = 1
# x += 1
# print("int +=")
# print(x)
# x -= 1
# print("int -=")
# print(x)
# x *= 3
# print("int *=")
# print(x)
# x /= 2
# print("int /=")
# print(x)

# imm float only
# x = 1.1
# x += 1.2
# print("float +=")
# print(x)
# x -= 1.1
# print("float -=")
# print(x)
# x *= 3.3
# print("float *=")
# print(x)
# x /= 2.2
# print("float /=")
# print(x)
# 
# # variable value
# 
# x = 5
# y = 2
# x += y
# print("var +=")
# print(x)

# #Functions
# print("----- Functions -----")
# 
# def func1(n1, n2, n3):
#     print(n1, n2, n3)
# 
# func1(1, 2, 3)
# 

# def func2(n1, n2, n3, n4, n5, n6, n7, n8, n9):
#     print(n1, n2, n3, n4, n5, n6, n7, n8, n9)
# 
# func2(1, 2, 3, 4, 5, 6, 7, 8, 9)
# 
# #Arrays
# print("----- Arrays -----")
# 
# arr = [11, 22, 33, 44]
# print(arr[0])
# print(arr[1])
# print(arr[2])
# print(arr[3])
# 
# arr2 = [11, 22, 33, 44, 55, 66]
# n = 1
# arr3 = [0, 1, 2, 3]
# arr4 = [0, 1, 2, 3]
# for i in range(arr4[0], arr3[3]):
#     print(arr2[arr3[arr4[i]]])
# 
# x = [5,6,7]
# y = x
# z = [11, 22, 33]
# 
# y[1] = z[2]
# print(x[1])