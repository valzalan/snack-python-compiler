import ast

# TODO use project dir
path = "/Users/macintosh/Projects/python-compiler/PythonCompiler/Tests/test.py"
file = open(path, "r")
content = file.read()
astResult = ast.parse(content)