print(str)
print(type(""))
print(str())
# TODO: Add more str constructor tests here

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