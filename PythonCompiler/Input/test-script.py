# EXAMPLE SCRIPTS

# ---------- Factorial ----------
# Result for num=6: 720
# def factorial(num):
#     f = 1
#     for i in range(1, num + 1):
#         f *= i
    # print("The factorial of", num, "is", f)

# ---------- Fibonacci ----------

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

# ---------- Prime numbers in range ----------
# def prime():
#     x, y = 2, 7  # define the range [x, y]
# 
#     # create a boolean list to mark primes, assume all are prime initially
#     primes = [True] * (y + 1)
# 
#     # 0 and 1 are not prime
#     primes[0], primes[1] = False, False
# 
#     # Sieve of Eratosthenes to mark non-primes
#     for i in range(2, int(y ** 0.5) + 1):
#         if primes[i]:
#             for j in range(i * i, y + 1, i):
#                 primes[j] = False
# 
#     # collect primes in the range [x, y]
#     res = [i for i in range(x, y + 1) if primes[i]]
#     print(res if res else "No")

# RUN BENCHMARK
# def benchmark():
#     print("start")
#     for _ in range(0, 1000000):
#         fib(30)
#         # factorial(6)
#     print("end")

# benchmark()

x = 2.12345
y = 9.99
print(x)
print(5.4321)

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

#TODO:!!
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