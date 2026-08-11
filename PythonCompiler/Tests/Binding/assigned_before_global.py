x = 1
def f():
    x = 2
    global x    # SyntaxError: name 'x' is assigned to before global declaration