# Printing
print("----- Printing -----")
print("hi")
print(1)
print(-1)
print(1.1)
print(-1.1)
print(1.0)
print(0.001)
print(True)
print(False)
print(3 + 2 * 4 - 1)

print("----- Strings -----")
x2 = '''
single quoted
multiline

string
'''

print(x2)
x3 = """
double

quoted multiline string
"""
print(x3)
print("implicit string literal joining:")
print("spam" 'eggs' """third
newline""" '''singletriple

end''')
print("unicode characters:")
print("öüóőúáűéí语言处理😊🎈🎉🎊")
print("len: bytes vs code points:")
print(len("café"))
print(len("αβγ"))
print(len("语言"))
print(len("😀🎈"))
print("indexing:")
print("café"[3])
print("café"[-1])
print("😀🎈"[0])
print("aλb"[1])

print("slicing:")
print("café"[1:3])
print("αβγδ"[1:3])
print("😀🎈🎉"[0:2])
print("αβγδ"[::-1])
print("café"[::-1])
print("😀🎈🎉"[::-1])
s = "stringy"
print(s[1])
print(s[1:4])
print(s[0:3])
print(s[2:2])
print(s[2:100])

print("concat, multiply:")
str1 = "café"
str2 = "😀"
print(len(str1 + str2))
str1 = "asd"
str2 = "fgh"
print(str1 + str2)
str = "é"
print(str * 3)
print(len(str * 3))
s = "ab"
print(s * -1 == "")

print("equality, hashing:")
print("café" == "café")
d = {"café": 1}
print("café" in d)
s = {"🎈", "🎉"}
print("🎈" in s)
print("Py" in "Python")
print("py" in "Python")
print("" in "asd")

print("builtin string methods:")
print("join:")
print('-'.join('Python'))
print(', '.join(['spam', 'spam', 'spam']))

print("split:")
print('1,2,3'.split(','))
print('1,2,3'.split(',', maxsplit=1))
print('1,2,,3,'.split(','))
print('1<>2<>3<4'.split('<>'))
print('1 2 3'.split())
print('1 2 3'.split(maxsplit=1))
print('   1   2   3   '.split())
print('   spacious   '.strip())
print('www.example.com'.strip('cmowz.'))
print('#....... Section 3.2.1 Issue #32 .......'.strip('.#! '))
print("abcde".replace("", "-"))
print('spam, spam, spam'.replace('spam', 'eggs'))
print('spam, spam, spam'.replace('spam', 'eggs', 1))
print("hi".startswith("hello"))
print("hello".startswith("hello", 0, 3))
print("hello".startswith(""))
print("héllo".startswith("l", 2))
print("hello".startswith("lo", -2))
print("ab".startswith("abcd"))
print("abc".startswith("x"))
print("hello".startswith(("x", "y", "he")))
print("hello".startswith(("x", "y", "z")))
print("hello".startswith(()))
print("hello".startswith(""))

# Arithmetic
# TODO: Add constant variations as well!
# TODO: FloorDiv missing!

print("----- Binary operators -----")
x = 1
y = 2
a = x + y
print("int add:")
print(a)

x = 1.1
y = 2.2
a = x + y
print("float add:")
print(a)

x = 1
y = 2.2
a = x + y
print("int, float add:")
print(a)

x = 1.1
y = 2
a = x + y
print("float, int add:")
print(a)

x = 5
y = 3
a = x - y
print("int sub:")
print(a)

x = 5.5
y = 3.3
a = x - y
print("float sub:")
print(a)

x = 5
y = 3.3
a = x - y
print("int, float sub:")
print(a)

x = 5.5
y = 3
a = x - y
print("float, int sub:")
print(a)

x = 2
y = 4
a = x * y
print("int mult:")
print(a)

x = 2.2
y = 4.4
a = x * y
print("float mult:")
print(a)

x = 2
y = 4.4
a = x * y
print("int, float mult:")
print(a)

x = 2.2
y = 4
a = x * y
print("float, int mult:")
print(a)

x = 4
y = 2
a = x / y
print("int div:")
print(a)

x = 4.4
y = 2.2
a = x / y
print("float div:")
print(a)

x = 4
y = 2.2
a = x / y
print("int, float div:")
print(a)

x = 4.4
y = 2
a = x / y
print("float, int div:")
print(a)

a = 2
c = 4.7
d = 9
x = d / a * c / d
print("d / a * c / d:")
print(x)

n = 4
x = (n * (n + 1) / 2) * (2 * n + 1) / 3
print("(n * (n + 1) / 2) * (2 * n + 1) / 3:")
print(x)

a = 9
x = -a
print("negate int:")
print(x)

a = 7.9
x = -a
print("negate float:")
print(x)

a = -9
x = -a
print("negate negative int:")
print(x)

a = -7.9
x = -a
print("negate negative float:")
print(x)

a = 1
b = 3
x = (-a + b) * -(b * b)
print("(-a + b) * -(b * b):")
print(x)

n = 7
x = -((n * (n + 1) / 2) * (2 * n + 1) / 3)
print("-((n * (n + 1) / 2) * (2 * n + 1) / 3):")
print(x)

a = True
x = not a
print("not True:")
print(x)

a = False
x = not a
print("not False:")
print(x)

a = 126
x = ~a
print("invert:")
print(x)

a = -321
x = ~a
print("negative invert:")
print(x)

a = 0
x = ~a
print("zero invert:")
print(x)

a = 10
b = 4
x = a % b
print("int mod:")
print(x)

a = 2
b = 4
x = a ** b
print("int pow:")
print(x)

a = 2
b = 0
x = a ** b
print("int pow 0 exp:")
print(x)

a = 2
b = 1
x = a ** b
print("int pow 1 exp:")
print(x)

a = 8
b = -2
x = a ** b
print("int pow negative exp:")
print(x)

a = 2.2
b = 4.4
x = a ** b
print("float pow:")
print(x)

a = 4.4
b = -2.2
x = a ** b
print("float pow negative exp:")
print(x)

a = 2
b = 4.4
x = a ** b
print("int, float pow:")
print(x)

a = 2.2
b = 4
x = a ** b
print("float, int pow:")
print(x)

a = 7
b = 9
x = a & b
print("bit and:")
print(x)

a = 345
b = 7128
x = a & b
print("bit or:")
print(x)

a = 345
b = 7128
x = a ^ b
print("bit xor:")
print(x)

a = 345
b = 3
x = a << b
print("lshift:")
print(x)

a = 345
b = 3
x = a >> b
print("rshift:")
print(x)

print("---- list multiply -----")
print([1] * 3)
print([1, 2] * -3)

x = True
y = False
a = x and y
print("and:")
print(a)

# TODO: Add more like this!
a = 2
b = 3
x = a and b
print(x)

x = True
y = False
a = x or y
print("or:")
print(a)

x = True
y = False
a = (x or y) and x
print("(x or y) and x:")
print(a)

x = True
y = False
a = (x or y) and (x and y)
print("(x or y) and (x and y):")
print(a)

x = 9.9
y = 2.2
a = x % y
print("float mod:")
print(a)

x = 4.4
y = 2.2
a = x ** y
print("float pow:")
print(a)

print("----- AugAssignment -----")

# Imm int only
x = 1
x += 1
print("int +=")
print(x)
x -= 1
print("int -=")
print(x)
x *= 3
print("int *=")
print(x)
x /= 2
print("int /=")
print(x)

# imm float only
x = 1.1
x += 1.2
print("float +=")
print(x)
x -= 1.1
print("float -=")
print(x)
x *= 3.3
print("float *=")
print(x)
x /= 2.2
print("float /=")
print(x)

# variable value

x = 5
y = 2
x += y
print("var +=")
print(x)

# TODO:!!!
print("----- Comparisons (as values) -----")
# TODO: Need to add zero extend instruction, OR implement proper static compute of Compare nodes.
# print(1 == 1)
# print(1 != 2)
# print(3 < 5)
# print(5 <= 5)
# print(9 > 2)
# print(2 >= 7)
print("a" == "a")
print("a" != "a")
print("a" == "b")

fruits = ["apple", "banana", "cherry"]
print("apple" in fruits)
print("apple" not in fruits)
print("asd" in fruits)
print("asd" not in fruits)

# Conditionals
print("----- Conditionals -----")

if True:
    print("const true")

if False:
    print("const false")
else:
    print("else const false")

x = True
if x:
    print("var true")

# TODO: Add more if tests like this with ints and floats and zeroes
x = -0.0
if x:
    print("FAIL: -0.0 true")
else:
    print("-0.0 false")

x = False
y = True
if x:
    print("var false")
elif y:
    print("var elif true")
else:
    print("var else")

x = 2
y = 1
if x < y:
    x = 3
elif x == y:
    x = 5
else:
    x = 7
y = 9
print(x)
print(y)

# Loops
print("----- For loops -----")

print("for i in range(-10, 0):")
for i in range(-10, 0):
    print(i)

print("for i in range(0, 5, 2):")
for i in range(0, 5, 2):
    print(i)

print("for i in range(7, 0, -1):")
for i in range(7, 0, -1):
    print(i)

print("for i in range(0, 10) SKIP 5:")
for i in range(0, 10):
    if i == 5:
        continue
    print(i)

print("for i in range(0, 10) BREAK 3:")
for i in range(0, 10):
    if i == 3:
        break
    print(i)

print("Skipped for loop else:")
for n in range(5):
    if n == 3:
        print("Skipping for loop else.")
        break
else:
    print("I shouldn't be printed!")

print("For loop else branch:")
for n in range(3):
    print(n)
else:
    print("For else")

print("Noop for loop:")
for n in range(10):
    break

print("loop variable is not erased after loop:")
for keepme in range(3):
    pass
print(keepme)
    
print("----- While loops -----")

x = 1
while x < 5:
    print(x)
    x = x + 1

x = 10
while x >= 5:
    print(x)
    x = x - 1

print("Noop while:")
while True:
    break
    # TODO: This statement can't be compiled rn, because we throw when block is closed. Later we can just print warning instead,
    # but keep the exception now for development
    # print("I shouldn't print")

print("While else branch:")
count = 3
while count > 0:
    print(count)
    count -= 1
else:
    print("While else")

print("While else skipped:")
while True:
    print("Skipping else.")
    break
else:
    print("I should be skipped!")

print("----- Builtin functions -----")
print("abs:")
print(abs(-5))
print(abs(3))
print(abs(-7.7))
print(abs(9))
print(abs(True))
print(abs(False))

print("all:")
# TODO: Maybe unnecessary to test bool casting edge cases here
# TODO: Test bool casting edge cases separately!
x = []
print(all(x))
x = [1,2,3,4]
print(all(x))
x = [1,2.2,3,4]
print(all(x))
x = [1,2,0,4]
print(all(x))
x = [1,2,0.0,4]
print(all(x))
x = [1,2,True,4]
print(all(x))
x = [1,2,False,4]
print(all(x))

print("bool:")
# TODO: These should be tested with variables! Those go through another path! These get folded into constants.
print(bool())
print(bool([]))
print(bool([1]))
print(bool({}))
print(bool({1}))
print(bool(""))
print(bool("asd"))
print(bool(True))
print(bool(False))
print(bool(0))
print(bool(0.0))
print(bool(1))
print(bool(1.1))

print("int:")
print(int(10))
print(int(12.5))
print(int(True))
print(int(False))
print(int())

print("next:")
it = iter([1,2,3])
print(next(it, 9))
print(next(it, 9))
print(next(it, 9))
print(next(it, 9))

print("ord:")
print(ord('a'))
print(ord('€'))

print("zip:")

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

# Functions
print("----- Functions -----")

def func1(n1, n2, n3):
    return n1 + n2 + n3

print("simple function:")
print(func1(1, 2, 3))

def func2(n1):
    res = n1 + 1
    return res

def func3(n1, n2):
    res = func2(n1) + n2
    return res

print("nested function calls to check proper stack frames:")
print(func3(1, 1))

print("multiple type return function:")
def func(n):
    if n == 1:
        return 9
    if n == 2:
        return 3.3
    if n == 3:
        return True
    if n == 4:
        return "func4"

print(func(1))
print(func(2))
print(func(3))
print(func(4))

print("call variable assigned function:")

def func1():
    print("func1")

def func():
    print("func2")
    return func1

x = func()
x()

print("recursive function call:")

count = 0

def recursive():
    global count
    print(count)
    count += 1
    if count == 10:
        return
    recursive()

recursive()

print("Spilled func args:")
def spillArgs(n1, n2, n3, n4, n5, n6, n7, n8, n9):
    print(n1, n2, n3, n4, n5, n6, n7, n8, n9)

spillArgs(1, 2, 3, 4, 5, 6, 7, 8, 9)

print("Default arguments:")
def defargs(a = 1, b = 2, c = 3):
    print(a,b,c)

defargs(9)

print("Default arguments with expressions:")
def def1():
    return 1

bdef = 2

def defargse(a = def1(), b = bdef, c = (3+5)):
    print(a,b,c)

defargse()

print("Keyword arguments:")
def keywords(a, b):
    print(a, b)

xk = keywords

xk(b = 8, a = 7)

print("*args:")
def argsfunc(*args):
    print(args)

argsfunc(5,6,7,8)

print("positional + *args:")
def posandargs(a, b, *args):
    print(a, b)
    print(args)

posandargs(15,16,17,18)

print("**kwargs:")
def kwargs(**kwargs):
    print(kwargs)

kwargs(key1 = 1, key2 = 2)

print("*args + **kwargs:")
def argsandkwargs(*args, **kwargs):
    print(args)
    print(kwargs)

argsandkwargs(1, 2, key1 = 3, key2 = 4)

print("positional + *args + **kwargs:")
def mixedArgs(a, b, *args, **kwargs):
    print(a, b)
    print(args)
    print(kwargs)

mixedArgs(1, 2, 3, 4, key1 = 5, key2 = 6)

print("----- Lists -----")

arr = [1, 2, 3, 4]
print(arr[0])
print(arr[1])
print(arr[2])
print(arr[3])

arr[0] = 5
print(arr[0])
arr[1] = 6
print(arr[1])

arr[-1] = 8
print(arr[-1])
arr[-2] = 7
print(arr[-2])

arr[1 + 2] = 99
print(arr[3])

x = 2
arr[x] = 98
print(arr[x])

arr2 = [11, 22, 33, 44, 55, 66]
n = 1
arr3 = [0, 1, 2, 3]
arr4 = [0, 1, 2, 3]
for i in range(arr4[0], arr3[3]):
    print(arr2[arr3[arr4[i]]])

x = [5,6,7]
y = x
z = [17, 18, 19]

y[1] = z[2]

print(x[1])

print("----- List slicing -----")
xs = [1, 2, 3, 4, 5]
print(xs[1:4])
print(xs[0:3])
print(xs[2:2])
print(xs[2:100])
print(xs[:3])
print(xs[3:])
print(xs[:])
print(xs[::])
print(xs[-3:])
print(xs[:-2])
print(xs[-4:-1])
print(xs[::2])
print(xs[1:6:2])
print(xs[::-1])
print(xs[5:0:-1])

print("----- List comprehensions -----")

print("simple list comprehension:")
a = [2, 3, 4, 5]
print([val ** 2 for val in a])

print("list comp with single if:")
a = [-2, -1, 0, 1, 2]
print([x for x in a if x > 0])

print("list comp with multiple ifs:")
print([x for x in range(20) if x % 2 == 0 if x > 5])

print("list comp with multiple generators:")
grid = [[1, 2], [3, 4], [5]]
print([x for row in grid for x in row])

print("----- Tuples -----")
t = (1, 2, 3)
print(t[0])
print(t[-1])
# TODO:!!!
# a, b = 1, 2
# a, b = b, a
# print(a)
# print(b)
print(tuple([4, 5, 6]))

print("----- Tuple slicing -----")
ts = (1, 2, 3, 4, 5)
print(ts[1:4])
print(ts[0:3])
print(ts[2:2])
print(ts[2:100])
print(ts[:3])
print(ts[3:])
print(ts[:])
print(ts[::])
print(ts[-3:])
print(ts[:-2])
print(ts[-4:-1])
print(ts[::2])
print(ts[1:6:2])
print(ts[::-1])
print(ts[5:0:-1])

print("----- Sets -----")
s = {1, 2, 3}
print(s)
s.add(4)
print(s)
s.remove(2)
print(s)
print(set([7, 7, 8]))

print("----- Set comprehensions -----")

print({x * x for x in range(5)})
print({x for x in range(10) if x % 2 == 0})
print({x + y for x in range(3) for y in range(3) if x != y if x + y > 1})
# TODO: (string iteration)
# print({c for word in ["ab", "cd"] for c in word})

print("----- Dicts -----")
m = {"a": 1, "b": 2}
print(m["a"])
m["c"] = 3
print(m["c"])
print(dict())

print("----- Dict comprehensions -----")

print({x: x * x for x in range(5)})
print({x: x * x for x in range(10) if x % 2 == 0})

print("----- Dict unpacking -----")
a = {"x": 1, "y": 2}
print({**a, "z": 3})
print({None: a, "z": 3})

def dictUnpackFunc(x, y, z):
    print(x, y, z)

d = {'x': 1, 'y': 2, 'z': 3}

dictUnpackFunc(**d)

print("----- Range slicing -----")
rs = range(1,6)

print(rs[1:4])
print(rs[0:3])
print(rs[2:2])
print(rs[2:100])
print(rs[:3])
print(rs[3:])
print(rs[:])
print(rs[::])
print(rs[-3:])
print(rs[:-2])
print(rs[-4:-1])
print(rs[::2])
print(rs[1:6:2])
print(rs[::-1])
print(rs[5:0:-1])

print("----- Slice builtin -----")
print(slice(1, 10))

print("------ locals, globals and nonlocals -------")
def printGlobal():
    print(x)

x = 5
printGlobal()
x = 8
printGlobal()

print("should not override globals:")
x = 1
y = 2
def func():
    # global x, y
    x = 7
    y = 5


print(x, y)
func()
print(x, y)

print("Modify globals inside function:")

def func():
    global mglobal1, mglobal2
    mglobal1 += 1
    mglobal2 += 1

mglobal1 = 0
mglobal2 = 0
print(mglobal1, mglobal2)
func()
print(mglobal1, mglobal2)
func()
print(mglobal1, mglobal2)

print("global statement for function:")
def func1():
    print("func1")

def func2():
    global func1
    def func1():
        print("innerFunc1")

    func1()

func1()
func2()
func1()

print("add new global inside function:")
def func():
    global newGlobal
    newGlobal = 3

func()
print(newGlobal)

print("Dynamically add new global and reference it directly:")
globals()["dynamic_var"] = "I am alive!"
print(dynamic_var)

print("nonlocals:")

def func():
    def innerFunc():
        nonlocal x, y
        x += 1
        y += 1

    x = 0
    y = 0
    innerFunc()
    print(x, y)
    innerFunc()
    print(x, y)

func()


print("------ Example function tests -------")
print("factorial(6):")

# ---------- Factorial ----------
# Result for num=6: 720
def factorial(num):
    f = 1
    for i in range(1, num + 1):
        f *= i
    print("The factorial of")
    print(num)
    print("is")
    print(f)

factorial(6)

print("fib(30):")
# ---------- Fibonacci ----------
def fib(n):
    num1 = 0
    num2 = 1
    next_number = num2
    count = 1

    while count <= n:
        print(next_number)
        count += 1
        num1, num2 = num2, next_number
        next_number = num1 + num2

fib(30)

print("compound_interest(10000, 10, 5):")
def compound_interest(principal, rate, time):
    x = 1 + rate / 100
    y = x ** time
    amount = principal * y
    ci = amount - principal
    print(ci)

compound_interest(10000, 10, 5)

class Counter:
    count = 1

print("Class attributes:")
print(Counter.count)
c = Counter()
print(c.count)

print("Instance attr, init with args, methods:")
class Point:
    def __init__(self, x, y):
        self.x = x
        self.y = y

    def sum(self):
        return self.x + self.y

    def shift(self, d):
        self.x += d
        return self.sum()

p = Point(3, 4)
print(p.x)
print(p.y)
print(p.sum())
print(p.shift(10))
print(p.x)

p.y = 100
print(p.y)
print(p.sum())


print("Basic inheritance:")
class Base:
    def __init__(self):
        print("Base.__init__")
        self.a = 1
        
    def print(self):
        print("Base.print")

class Derived(Base):
    def __init__(self):
        print("Derived.__init__")
        super(Derived, self).__init__()
        self.a = 10
        self.b = 2
    
    def print(self):
        print("Derived.print")

x = Base()
print(x.a)
x.print()

x = Derived()
print(x.a)
print(x.b)
x.print()

def nestedFuncAndClass():
    class NestedClass:
        x = 567

        def NestedClassFunc(self):

            class NestedClassFuncClass:
                x = 3456

                def NestedClassFuncClassFunc(self):
                    print("NestedClassFuncClassFunc!")

            p = NestedClassFuncClass()
            p.NestedClassFuncClassFunc()
            print(p.x)

    p = NestedClass()
    print(p.x)
    p.NestedClassFunc()

nestedFuncAndClass()

print("Basic closure:")
def basicClosureOuter():
    def basicClosureInner():
        print(y)
    y = 1
    basicClosureInner()

basicClosureOuter()

print("Captured parameter:")
def capturedParamOuter(x):
    def capturedParamInner():
        print(x)
    capturedParamInner()
capturedParamOuter(5)

print("Captured function:")
def captureFunc():
    def a():
        b()
    def b():
        print("b")
    a()
captureFunc()

print("Captured class:")
def captureClass():
    class C:
        name = "C"
        
    def make():
        return C()
    return make

m = captureClass()
print(m().name)

print("Multiple inheritance:")

class Animal:
    kingdom = "Animalia"
    def describe(self):
        print("an animal")
    def move(self):
        print("moves")

class Swimmer(Animal):
    def describe(self):
        print("a swimmer")
        super(Swimmer, self).describe()

class Flyer(Animal):
    def describe(self):
        print("a flyer")
        super(Flyer, self).describe()

class Duck(Swimmer, Flyer):
    def describe(self):
        print("a duck")
        super(Duck, self).describe()

print(Duck.__bases__)
print(Duck.__mro__)

d = Duck()
d.describe()
d.move()
print(Duck.kingdom)
print(d.kingdom)
m = d.describe
m()

print("Cooperative init:")

class Config:
    def __init__(self):
        print("Config.init")
        self.base = 1

class Loggable(Config):
    def __init__(self):
        print("Loggable.init")
        super(Loggable, self).__init__()
        self.logged = 2

class Serializable(Config):
    def __init__(self):
        print("Serializable.init")
        super(Serializable, self).__init__()
        self.serialized = 3

class Service(Loggable, Serializable):
    def __init__(self):
        print("Service.init")
        super(Service, self).__init__()
        self.ready = 4

s = Service()
print(s.base)
print(s.logged)
print(s.serialized)
print(s.ready)