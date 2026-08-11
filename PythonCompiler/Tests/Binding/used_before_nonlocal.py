def outer():
    y = 0
    def inner():
        print(y)
        nonlocal y    # SyntaxError: name 'y' is used prior to nonlocal declaration