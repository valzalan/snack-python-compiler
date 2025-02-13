
# arr = [1, 5, 9]
# arr[0] *= 2
# print(arr[0])

# x = 1
# y = 8
# n = y >> x
# print(n)

# print(1)
# print(2)
# print(3)

# x = [5,6,7]
# y = x
# z = [11, 22, 33]
# 
# y[1] = z[2]
# print(x[1])


# print(x[0])
# print(x[1])
# print(x[2])
# # y = x
# print(x[2])
# print(x[1])
# print(x[0])


# 11
# x1 = 2
# x2 = 9
# x = x1 | x2
# print(x)
# 
# # 0
# y1 = 1
# y2 = 2
# y = y1 & y2
# print(y)
# 
# # 1
# z1 = 2
# z2 = 3
# z = z1 ^ z2
# print(z)

# x = True
# y = True
# # # # z = True
# # # # 
# if y:
#     print("yep")
# else:
#     print("nope")

# print("wtf")
# print(True)

# x = True
# y = 1
# x = 2
# print(x + y)
# a = 2
# b = 3
# x = (a + b + 1) / 2
# print(x)

# 
# while x:
#     print("loopyloop")
#     if y == 3:
#         x = False
#     y += 1

# x = a and b or c
# 
# y = a or b
# 
# z = not a

# x = 1
# arr = [1, 5, 9]
# # arr[0] += 1
# y = arr[x]
# print(y)

# a = 2
# b = 3
# x = (1 + 2) / 1
# print(x)

# n = 30

# def fib(n):
#     # print(n)
#     num1 = 0
#     num2 = 1
#     next_number = num2
#     count = 1
# 
#     while count <= n:
#         # print(next_number)
#         count += 1
#         num1, num2 = num2, next_number
#         next_number = num1 + num2
# 
# print("start")
# for i in range(0, 100000):
#     fib(30)
# print("end")

# for i in range(0, 10):
#     print(i)
# def p4():
#     print(4)
#     
# def p3():
#     print(3)
#     p4()
#     
# def p2():
#     print(2)
#     p3()
#     
# print(1)
# p2()

# num = 6
# 
# print("Multiplication Table of", num)
# for i in range(1, 11):
#     print(num,"X",i,"=",num * i)

# n = 4
# sm = 0
# for i in range(1, n+1):
#     sm = sm + (i * i)
# print(sm)

# n = 2
# p = 2
# x = 2 ** 3
# print(x)

# n = 1
# count = 10
# 
# while count >= n:
#     count = count - 1
#     if count == 5:
#         continue
#     print(count)

# x = 1
# y = 1
# z = y + x
# print(z)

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

# x = 7
# z = 1
# 
# product = 1.0
# for counter in range(1, 1000, 1):
#     for dex in list(range(1, 360, 1)):
#         angle = radians(dex)
#         product *= sin(angle)**2 + cos(angle)**2
# return product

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

# print(a)
# print(b)

# x = 9
# print(x)

# x = 22
# print("test string")
# print(9999)
# print("hello")
# print(111)
# x = 77
# print(x)

#TODO:!!
# x = [11, 22, 33]
# y = x
# x[0] = 9
# print(y[0])


# for i in range(0, 3):
#     print(y[i])

# print(y[0])
# y[0] = y[1]
# a = y[0]
# print(a)
# a = y[1]
# print(a)
# a = 8
# print(a)
# x = [99, 88, 77, 66]
# x[1] = 100
# print(x[1])
# y[2] = x[1]
# print(y[2])

# a = y[1]
# print(y[0])

# print(y[1])
# a = arr[x]

# def test() -> int:
#     a = 9
#     b = 7
#     return a + b
# 
# print(test())

# x = 1
# y = 2
# z = y + x
# print(z)
# print(y + x)
# print(10 + 11)
# print(9 - 2)
# 
# z = y / x
# print(z)


# if x < y:
#     x = 3


# x = 1
# y = 2
# z = y / x
# if x < y:
#     x = 3
# else:
#     x = 4
# if x > y:
#     y = 4
#     if x >= y:
#         x = 5
#     x = 6
# x = 7
# y = 8

# import time
# start_time = time.time()

# x = 6 + 4
# print(x)
# y = 1
# print(y)
# z = x + y
# print(z)
# y = 2
# print(y - 1)
# print("done")

# def func1(n1, n2, n3, n4, n5, n6, n7, n8, n9):
#     print(n1, n2, n3, n4, n5, n6, n7, n8, n9)
# 
# func1(1, 2, 3, 4, 5, 6, 7, 8, 9)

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

#TODO:!!!
# 0 instead of 6105
# def compound_interest(principal, rate, time):
#     print(principal, rate, time)
#     x = 1 + rate / 100
#     print(x)
#     y = x ** time
#     print(y)
#     Amount = principal * y
#     print(Amount)
#     CI = Amount - principal
#     print(CI)
#     print("Compound interest is", CI)
# 
# compound_interest(10000, 10, 5)

# for i in range(0, 10):
#     if i == 5:
#         continue
#     print(i)

# TODO:! result is 19 instead of 30
# n = 4
# sum = 0
# for i in range(1, n+1):
#     sum += i**2
# # 
# print("The sum of squares of first", n, "natural numbers is", sum)

# n = 4
# x = (n * (n + 1) / 2) * (2 * n + 1) / 3
# print(x)

# n = 7
# sum = 0
# 
# for i in range(1, n + 1):
#     sum += i * i*i
#     
# print(sum)


# n = 5
# x = (n * (n + 1) / 2)
# y = (x * x)
# print(y)

# n = 7
# x = 0
# if n % 2 == 0 :
#     x = (n / 2) * (n + 1)
# else:
#     x = ((n + 1) / 2) * n
# 
# y = (x * x)
# print(y)

# print("test")
# print(4)
# print(True)
# print(3+3)
# print(False and False)
# x = 11
# print(x + 1)

# def func2(num):
#     for i in range(0, num):
#         print(i)
#         
# func2(3)
# func2(5)
# func2(7)
# x = (-1 + 3) * -(3 * 3)
# x = -x
# print(x)

# for i in range(0, 5):
#     print(i)
# func2()
# x = False
# 
# print(1, x, 3, 4)

# x = 10
# y = 0
# z = -3

# 
# for i in [0, 1, 2, 3]:
#     print(i)

# print("--- %s seconds ---" % (time.time() - start_time))

# x = 2
# print(2)


for i in range(-10, 0):
    print(i)
    
print("next")

for i in range(0, 5, 2):
    print(i)

print("next")

for i in range(7, 0, -1):
    print(i)
