print("----- Chained assignment: basics -----")
a = b = 1
print(a, b)                     # 1 1
a = b = c = d = e = f = 2
print(a, b, c, d, e, f)         # 2 2 2 2 2 2
a = a = 3
print(a)                        # 3
a = b = None
print(a, b, a is b)             # None None True

print("----- Chained assignment: RHS uses old value of a target -----")
x = 10
x = y = x * 2
print(x, y)                     # 20 20
p = 1
q = 2
p = q = p
print(p, q)                     # 1 1

print("----- Chained assignment: RHS evaluated exactly once -----")
calls = [0]
def counted():
    calls[0] += 1
    print("counted called")
    return calls[0]
a = b = c = counted()           # counted called (once)
print(a, b, c, calls[0])        # 1 1 1 1

print("----- Chained assignment: all targets share one object -----")
l1 = l2 = []
l1.append(1)
print(l1, l2, l1 is l2)         # [1] [1] True
# TODO:!!!
# del l1
# print(l2)

def make_list():
    print("make_list called")
    return [0]
r1 = r2 = make_list()           # make_list called
r2.append(5)
print(r1)                       # [0, 5]
d1 = d2 = {}
d2["k"] = "v"
print(d1)                       # {'k': 'v'}

print("----- Chained assignment: targets assigned left to right -----")
lst = [0, 0]
i = 0
i = lst[i] = 1                  # i = 1 first, then lst[1] = 1
print(i, lst)                   # 1 [0, 1]
lst = [0, 0]
i = 0
lst[i] = i = 1                  # lst[0] = 1 first, then i = 1
print(i, lst)                   # 1 [1, 0]
k = "a"
m = {}
k = m[k] = "b"                  # k = "b" first, then m["b"] = "b"
print(k, m)                     # b {'b': 'b'}
order = {}
order["x"] = order["y"] = order["z"] = 0
print(order)                    # {'x': 0, 'y': 0, 'z': 0}  (insertion order)

print("----- Chained assignment: evaluation order of target subexpressions -----")
# The RHS goes first, then each target's subexpressions right before
# that target is assigned.
def log(msg, value):
    print(msg)
    return value
store1 = [0]
store2 = [0]
log("container1", store1)[log("index1", 0)] = log("container2", store2)[log("index2", 0)] = log("value", 7)
# value
# container1
# index1
# container2
# index2
print(store1, store2)           # [7] [7]

print("----- Chained assignment: mixed target kinds -----")
class Box:
    pass
box = Box()
arr = [0, 0, 0]
dct = {}
name = box.attr = arr[1] = dct["key"] = "mixed"
print(name, box.attr, arr, dct) # mixed mixed [0, 'mixed', 0] {'key': 'mixed'}

print("----- Chained assignment: attribute target uses the old binding -----")
class Node:
    def __init__(self, label):
        self.label = label
        self.next = None
o = Node("old")
old = o
o.next = o = Node("new")        # old.next = new first, then o = new
print(old.label, old.next.label, o.label)   # old new new
print(old.next is o)            # True

print("----- Chained assignment: instance and class attributes -----")
class Point:
    origin_x = origin_y = 0
    def __init__(self):
        self.x = self.y = 5
pt = Point()
print(Point.origin_x, Point.origin_y)   # 0 0
print(pt.x, pt.y)               # 5 5

# TODO:!!!!
# print("----- Chained assignment: with tuple unpacking targets -----")
# t = (u, v) = (1, 2)
# print(t, u, v)                  # (1, 2) 1 2
# u, v = t2 = 3, 4
# print(u, v, t2)                 # 3 4 (3, 4)
# w = (s1, s2) = [5, 6]
# print(w, s1, s2)                # [5, 6] 5 6
# lst = [0, 0, 0]
# idx, lst[idx] = 1, 9            # idx = 1 first, then lst[1] = 9
# print(idx, lst)                 # 1 [0, 9, 0]

print("----- Chained assignment: scopes -----")
def local_chain():
    la = lb = 11
    return la + lb
print(local_chain())            # 22
g = 0
def global_chain():
    global g
    g = loc = 12
    return loc
print(global_chain(), g)        # 12 12
def outer():
    n = 0
    def inner():
        nonlocal n
        n = m = 13
        return m
    r = inner()
    return n, r
print(outer())                  # (13, 13)

print("----- Chained assignment: across basic blocks -----")
def side_true():
    print("side_true called")
    return True
tr = True
fa = False
a = b = tr and side_true()      # side_true called
print(a, b)                     # True True
a = b = fa and side_true()
print(a, b)                     # False False
a = b = fa or tr
print(a, b)                     # True True
if tr:
    a = b = "if-branch"
else:
    a = b = "else-branch"
print(a, b)                     # if-branch if-branch
total = acc = 0
for it in [1, 2, 3]:
    last = cur = it
    total = acc = total + cur
print(total, acc, last)         # 6 6 3
cnt = 0
while cnt < 3:
    cnt = seen = cnt + 1
print(cnt, seen)                # 3 3

# TODO:!!
# print("----- Chained assignment: starred and slice targets -----")
# a = *b, c = [1, 2, 3]
# print(a, b, c)                  # [1, 2, 3] [1, 2] 3
# lst = [0, 0, 0, 0]
# lst[1:3] = other = [8, 9]
# print(lst, other)               # [0, 8, 9, 0] [8, 9]

# TODO:!!!
# print("----- Chained assignment: walrus in the RHS -----")
# a = b = (c := 4)
# print(a, b, c)                  # 4 4 4

# TODO:!!!
# print("----- Chained assignment: a later target raises -----")
# x = None
# short = [0]
# try:
#     x = short[5] = 1
# except IndexError:
#     print("IndexError")         # IndexError
# print(x)                        # 1  (x was already assigned)

# TODO:!!
# print("----- Chained assignment: self-referential list -----")
# a = a[0] = [0]
# print(a)                        # [[...]]  (list printing needs a recursion guard)