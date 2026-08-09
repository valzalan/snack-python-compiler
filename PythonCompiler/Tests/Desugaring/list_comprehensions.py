a = [1,2,3,4,5]
b = [6,7,8,9,10]
c = [11,12,13]

# Assign.Value
print("Assign.Value:")
r = [i for i in a]
print(r)

# TODO: List concatenation not yet implemented!!
# AugAssign.Value
# r += [i for i in a]
# print(r)

# Return.Value
print("Return.Value:")
def f():
    return [i for i in a]

print(f())

# If.Test
print("If.Test:")
if [i for i in a]:
    print("If.Test")
    pass

# While.Test
print("While.Test:")
while [i for i in a]:
    print("While.Test")
    break

# For.Iter
print("For.Iter")
for x in [i for i in a]:
    print(x)
    pass

#TODO: FunctionDef parameter default
print("FunctionDef parameter default:")
def f(x, p=[i for i in a]):
    print("x: ", x)
    print("p: ", p)

# TODO: ClassDef.Bases
# class C([i for i in a][0]): pass

# bare expression statement
print("Bare expression statement:")
[i for i in a]

# TODO: nested body
# print("Nested body:")
# if True:
#     r = [i for i in a]
#     print(r)

# TODO: List concat not yet implemented!!
# BinaryExpr.Left / .Right
# print("BinaryExpr:")
# r = [i for i in a] + [j for j in b]
# print(r)

# UnaryExpr.Operand
print("UnaryExpr:")
r = not [i for i in a]
print(r)

# TODO: BooleanExpr.Values
# print("BooleanExpr:")
# r = [i for i in a] or [j for j in b]
# print(r)

# TODO: Compare.Left / .Comparators
# print("Compare:")
# r = [i for i in a] == [j for j in b]
# print(r)

# Call.Args
print("Call.Args:")
print([i for i in a])

# Call.Func
print("Call.Func:")
def fsfunc():
    print("fsfunc")
fs = [fsfunc]
([f for f in fs][0])()

# TODO: Evaluating the hoisted list comp before the other args with possible side effects can cause problems!!!!
# Call.Keywords
print("Call.Keywords:")
f(x=[i for i in a])

# TODO: Attribute.Value
# print("Attribute.Value:")
# r = [i for i in a].count(0) #.count is not implemented yet.
# print(r)

# Subscript.Value
print("Subscript.Value:")
r = [i for i in a][0]
print(r)

#TODO: Slice.Lower / .Upper
# r = a[[i for i in b][0]:[j for j in c][0]]

# ListLiteral.Elements
print("ListLiteral.Elements:")
r = [[i for i in a], 0]
print(r)

# TupleLiteral.Elements
print("TupleLiteral.Elements:")
r = ([i for i in a], [j for j in b])
print(r)

# SetLiteral.Elements
print("SetLiteral.Elements:")
r = {[i for i in a][0]}
print(r)

# DictLiteral.Values
print("DictLiteral.Values:")
r = {'k': [i for i in a]}
print(r)

# DictLiteral.Keys
print("DictLiteral.Keys:")
r = {[i for i in a][0]: 1}
print(r)