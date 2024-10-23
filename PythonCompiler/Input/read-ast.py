import ast

# TODO use project dir
path = "/Users/zalan/Projects/python-compiler/PythonCompiler/Input/test-script.py"
file = open(path, "r")
content = file.read()
astResult = ast.parse(content)