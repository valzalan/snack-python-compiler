def outer():
    y = 0
    def inner():
        y = 2
        nonlocal y    # SyntaxError: name 'y' is assigned to before nonlocal declaration