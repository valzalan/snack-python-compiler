def outer():
    def f(a):
        nonlocal a    # SyntaxError: name 'a' is parameter and nonlocal