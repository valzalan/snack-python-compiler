import ast
# from pprintast import pprintast as ppast # OR: from pprintast import ppast

path = "/Users/zalan/Projects/python-compiler/PythonCompiler/Input/test-script.py"
file = open(path, "r")
content = file.read()
# ppast(content)
astResult = ast.parse(content)
print("")