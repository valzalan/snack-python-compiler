x = 1
def f():
    global x
    nonlocal x    # SyntaxError: name 'x' is nonlocal and global