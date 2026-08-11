def outer():
    def inner():
        nonlocal z    # SyntaxError: no binding for nonlocal 'z' found