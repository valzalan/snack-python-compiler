print("----- bool type -----")
print(bool)                                # <class 'bool'>
print(type(True))                          # <class 'bool'>
print(bool.__name__)
print(bool.__base__)
print(bool.__bases__)
print(bool.__mro__)

print("----- bool(): no arguments -----")
print(bool())                              # False

print("----- bool(): from None -----")
print(bool(None))                          # False

print("----- bool(): from bool -----")
print(bool(True))                          # True
print(bool(False))                         # False

print("----- bool(): from int -----")
print(bool(0))                             # False
print(bool(1))                             # True
print(bool(-1))                            # True
print(bool(42))                            # True

print("----- bool(): from float -----")
print(bool(0.0))                           # False
print(bool(-0.0))                          # False
print(bool(0.1))                           # True
print(bool(-3.14))                         # True

print("----- bool(): from string -----")
print(bool(""))                            # False
print(bool("a"))                           # True
print(bool("False"))                       # True   (non-empty -> truthy)
print(bool("0"))                           # True

print("----- bool(): from list -----")
print(bool([]))                            # False
print(bool([0]))                           # True   ([0] is truthy)

print("----- bool(): from tuple -----")
print(bool(()))                            # False
print(bool((0, 1)))                        # True

print("----- bool(): from dict -----")
print(bool({}))                            # False
print(bool({0: 0}))                        # True

print("----- bool(): from set -----")
print(bool(set()))                         # False
print(bool({0}))                           # True

print("----- Boolean: literals (fold path) -----")
# These are expected to be constant-folded; kept to cover that path.
print(not True)                 # False
print(not False)                # True
print(True and False)           # False
print(False or True)            # True
print(True and True and False)  # False
print(False or False or True)   # True
print(not True and False)       # False
print(not (True or False))      # False
print(1 and 2)                  # 2
print(0 or 5)                   # 5

print("----- Boolean: not -----")
t = True
f = False
print(not t)                    # False
print(not f)                    # True
print(not not t)                # True
print(not not f)                # False
# not with reassignment (non-constant path)
a = True
print(not a)                    # False
a = False
print(not a)                    # True

print("----- Boolean: not precedence vs and/or -----")
t = True
f = False
print(not t and f)              # (not t) and f => False
print(not (t and f))            # not (False) => True
print(not t or f)               # (not t) or f => False
print(not (t or f))             # False
print(t and not f)              # True
print(f or not f)               # True

print("----- Boolean: truthy/falsy via not -----")
i0 = 0
i1 = 1
in5 = -5
fl0 = 0.0
fln0 = -0.0
flpi = 3.14
s_empty = ""
s_a = "a"
l_empty = []
l_one = [0]
d_empty = {}
d_one = {"a": 1}
t_empty = ()
t_one = (1,)
none_val = None
print(not i0)                   # True
print(not i1)                   # False
print(not in5)                  # False
print(not fl0)                  # True
print(not fln0)                 # True
print(not flpi)                 # False
print(not s_empty)              # True
print(not s_a)                  # False
print(not l_empty)              # True
print(not l_one)                # False
print(not d_empty)              # True
print(not d_one)                # False
print(not t_empty)              # True
print(not t_one)                # False
print(not none_val)             # True
# bool() for reference (variables)
print(bool(i0))                 # False
print(bool(fl0))                # False
print(bool(s_empty))            # False
print(bool(l_empty))            # False
print(bool(none_val))           # False

print("----- Boolean: and (bool vars) -----")
t = True
f = False
print(t and t)                  # True
print(t and f)                  # False
print(f and t)                  # False
print(f and f)                  # False

print("----- Boolean: or (bool vars) -----")
t = True
f = False
print(t or t)                   # True
print(t or f)                   # True
print(f or t)                   # True
print(f or f)                   # False

print("----- Boolean: chained and/or (3+ operands, variables) -----")
t = True
f = False
print(t and t and t)            # True
print(t and t and f)            # False
print(t and f and t)            # False (short-circuit at 2nd)
print(f and t and t)            # False
print(f or f or f)              # False
print(f or f or t)              # True
print(f or t or f)              # True
print(t or f or f)              # True
# mixed chain
print(t and t or f)             # True
print(f or t and t)             # True
print(f and t or t)             # True
print(t or f and f)             # True  (and binds tighter)
print((t or f) and f)           # False
print(t and (f or f))           # False

print("----- Boolean: precedence -----")
t = True
f = False
# and has higher precedence than or
print(t or f and f)             # True
print((t or f) and f)           # False
print(f and t or t)             # True
print(f and (t or t))           # False
print(not t and f)              # False
print(not (t and f))            # True
print(t and not f)              # True
print(not t or t)               # True

print("----- Boolean: and/or return the operand, not a bool -----")
# In Python 'and'/'or' return the last evaluated operand.
one = 1
two = 2
zero = 0
five = 5
s_empty = ""
s_a = "a"
l_empty = []
l_one = [1]
none_val = None
print(one and two)              # 2
print(two and one)              # 1
print(zero and five)            # 0
print(five and zero)            # 0
print(one or two)               # 1
print(zero or five)             # 5
print(zero or zero)             # 0
print(s_empty or s_a)           # "a"
print(s_a or s_empty)           # "a"
print(s_empty and s_a)          # ""
print(s_a and s_empty)          # ""
print(l_empty or l_one)         # [1]
print(l_one or l_empty)         # [1]
print(l_empty and l_one)        # []
print(none_val or one)          # 1
print(one or none_val)          # 1
print(none_val and one)         # None
print(one and none_val)         # None
# chained non-bool
print(one and two and 3)        # 3  (literal tail intentional: mixes var + literal)
three = 3
print(one and two and three)    # 3
print(one and zero and three)   # 0
print(zero or s_empty or five)  # 5
print(zero or zero or zero)     # 0

print("----- Boolean: with comparisons (non-constant) -----")
a = 1
b = 2
c = 3
print((a < b) and (c > b))      # True
print((a > b) or (c > b))       # True
print((a > b) and (c > b))      # False
print(not (a == a))             # False
print(not (a != a))             # True
print((c == c) or (a == b))     # True
print((c != c) and (a < b))     # False

print("----- Boolean: with if/while (truthiness in control flow, variables) -----")
i0 = 0
i1 = 1
s_empty = ""
s_hi = "hi"
l_empty = []
l_one = [1]
if i0:
    print("if 0 true FAIL")
else:
    print("if 0 false ok")
if i1:
    print("if 1 true ok")
if s_empty:
    print("if '' true FAIL")
else:
    print("if '' false ok")
if s_hi:
    print("if 'hi' true ok")
if l_empty:
    print("if [] true FAIL")
else:
    print("if [] false ok")
if l_one:
    print("if [1] true ok")
if not l_empty:
    print("not [] true ok")
if not l_one:
    print("not [1] true FAIL")
else:
    print("not [1] false ok")
# and/or in condition
x = 5
y = 0
if x and y:
    print("x and y true FAIL")
else:
    print("x and y false ok")
if x or y:
    print("x or y true ok")

print("----- Boolean: short-circuit / side effects -----")
def side_true():
    print("side_true called")
    return True
def side_false():
    print("side_false called")
    return False

t = True
f = False
# and: if first is falsy, RHS must NOT be evaluated
print(f and side_true())        # False       (side_true NOT called)
print(t and side_false())       # side_false called, then False
print(t and side_true())        # side_true called, then True
# or: if first is truthy, RHS must NOT be evaluated
print(t or side_false())        # True         (side_false NOT called)
print(f or side_true())         # side_true called, then True
# chained short-circuit: only up to the first falsy in 'and'
print(f and side_true() and side_true())   # False (neither call happens)
# chained short-circuit: only up to the first truthy in 'or'
print(t or side_true() or side_true())     # True  (neither call happens)

print("----- Boolean: nested parens -----")
t = True
f = False
one = 1
zero = 0
two = 2
print(((t and f) or (f or t)) and t)   # True
print(not ((t or f) and (f and t)))    # True
print((one and (zero or one)) and (two or zero))   # 2
print(((zero or one) and (two or zero)))           # 2

print("----- Boolean: double/triple not with non-bools -----")
i0 = 0
i1 = 1
s_empty = ""
s_hi = "hi"
l_empty = []
l_one = [1]
print(not not i0)               # False
print(not not i1)               # True
print(not not s_empty)          # False
print(not not s_hi)             # True
print(not not l_empty)          # False
print(not not l_one)            # True

# TODO: These shouldn't be here maybe?
print("----- Boolean: floats -----")
f0 = 0.0
f1 = 1.0
f15 = 1.5
print(f0 and f1)                # 0.0
print(f1 and f0)                # 0.0
print(f0 or f1)                 # 1.0
print(f1 or f0)                 # 1.0
print(not f0)                   # True
print(not f15)                  # False

print("----- Boolean: large chain -----")
t = True
f = False
one = 1
zero = 0
print(t and t and t and t and f)   # False
print(f or f or f or f or t)       # True
print(one or zero and zero)        # 1  (and binds tighter: 0 and 0 => 0, 1 or 0 => 1)
print(zero and one or zero)        # 0