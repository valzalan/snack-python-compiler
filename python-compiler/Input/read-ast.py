import ast

path = "/Users/zalan/Projects/python_project/python-compiler-dotnet/python-compiler/Input/test-script.py"
file = open(path, "r")
content = file.read()
astResult = ast.parse(content)