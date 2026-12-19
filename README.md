## Summary

Snack is an AOT compiler for python. It emits x86-64 assembly and implements its own runtime in C without depending on libpython. It uses its own IR and a custom backend.
After lowering to assembly it calls nasm for assembling and then it links the program with the runtime with gcc into a standalone native executable. The only external runtime dependency is libc. There are no optimization passes at the moment and everything goes through the most naive path possible.
There is also no GC yet, and no standard library.

## Status
This project is very much a work in progress. The supported language features are still growing, but it's already usable for small scripts without standard lib imports.
Some major areas that are still missing are: exceptions, try-catch, async, lambdas, pattern matching, formatted strings (tstrings, fstrings).
Modules and import support exists but it's very minimal. You can only import other user defined modules that are strictly next to your main script.
Error handling is not that great, using unsupported features could likely end with an unhandled crash.
You can find a detailed list of supported and unsupported features here: [SUPPORTED_FEATURES.md](SUPPORTED_FEATURES.md)

## Goals
The primary goal of this project is aimed at solving the distribution problem of python by generating small, self-contained binaries from python code
without depending on cpython in any way. This means that snack aims to be a drop-in replacement for cpython.
The secondary goal is of course improving performance. Although, currently it is slower than cpython by around 4x, I think there is a good chance this approach can be faster in the end. This won't be a focus until we get to feature parity.

## Installing
There are prebuilt binaries in the releases page, but these are **unsigned**.  
If you'd rather build from source, see [Build from source](#build-from-source).  
You will also need to have `nasm` and `gcc` installed on `PATH` to run the compiler. See the [Prerequisites](#prerequisites) section for exact version requirements.

## Usage
The cli is very minimal. There are no explicit option flags as of yet, just one input path and a second optional output name:
- `./snack <input-path> [output-name]` will produce a binary inside a directory called "Build" that the compiler creates in the same folder where the input file is.  
The input path can be relative or absolute. The final binary will have the same name as the input file (eg.: program.py -> program.exe), unless "output-name" is given. 

## Build from source
### Prerequisites
- .NET 9 SDK: https://dotnet.microsoft.com/en-us/download/dotnet/9.0
- NASM: https://www.nasm.us/pub/nasm/releasebuilds/
- GCC with C23 support
  - macOS: Xcode Command Line Tools
  - Windows: MinGW-w64 GCC (MSVC is not supported)

The release build embeds the runtime object files matching the host OS in the compiler binary. They are checked in under `PythonCompiler/Prebuilt/`.
If you want to regenerate these, run `./PythonCompiler/compile-runtime.sh` from the repo root. 

### Build

Checkout the release tag:
```
git checkout v0.1.0
```
then run this command from the repo root:

**macOS:**
```bash
dotnet publish PythonCompiler/PythonCompiler.csproj \
  -c Release -r osx-arm64 --self-contained true \
  -p:PublishSingleFile=true \
  -p:PublishTrimmed=true \
  -p:IncludeNativeLibrariesForSelfExtract=true
```

**Windows:**
```powershell
dotnet publish PythonCompiler/PythonCompiler.csproj `
  -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:PublishTrimmed=true `
  -p:IncludeNativeLibrariesForSelfExtract=true
```

This command will build the release version of the compiler inside
`PythonCompiler/bin/Release/net9.0/osx-arm64/publish/` on macOS, and
`PythonCompiler/bin/Release/net9.0/win-x64/publish/` on Windows.

## Roadmap
- Dunder support
- Proper import machinery, module support
- Exceptions
- String formatting
- Arbitrarily large integers
- Important standard library module implementations
- Pattern matching
- Lambdas
- GC
- Async

I'm also planning on implementing an assembler and linker so that there's no external toolchain requirements. It's not that important at the moment, so probably will do after we have the important language features done.

## How is this different
There are other projects that can produce a standalone binary, but all of them either bundle the interpreter or reuse cpython in some other way leading to large binary sizes and slow startup times. This project does neither.
This allows small binary sizes (hello world is 96kbs on macos). It also doesn't have an intermediate transpilation phase, like Nuitka, but rather generate machine code directly. This allows faster compilation times.

I think most of the other compiler projects for python got derailed eventually into being either a subset or a different language,
because performance concerns outweighed full python semantics. I want to avoid doing that. I think the distribution problem of python is 
worth the time on it's own. We'll see how much better this approach can be for performance later. I see plenty of opportunities
for it, but full python semantics is the first priority for this project.

## Remaining challenges
Most of the dynamic parts of python are already working. Everything is a boxed value with 
a type pointer, monkey patching is working for classes, and globals are fully dynamic, so you can even do this:

```python
globals()["dynamic_var"] = "I am alive!"
print(dynamic_var)
```

There are a couple of challenging parts that remain to be solved though:
- **Dynamic code execution (`eval`, `exec`)**
  - The simpler cases where the argument can be evaluated at compile time I think is not difficult to support.
  - For the other cases, I think we can just embed the compiler itself in the binary. This will require in-memory assembling and linking but that's already on the roadmap anyway.
- **C extensions**
  - API compatibility can be done like PyPy did it with `cpyext`.
  - ABI compatibility on the other hand is challenging. I haven't thought that much about it yet. Cpython's `abi3` initiative seems like a useful thing, we could match the stable ABI surface in our runtime objects to a certain degree.

## Supported platforms
It's being developed on macOS, Windows support is new, but working. If you're on apple silicon, you can use Rosetta 2 to run the generated binaries: `softwareupdate --install-rosetta`.

## Contributions
No contributions for the moment.

## Contact
LinkedIn: [/in/zalanvalko](www.linkedin.com/in/zalanvalko)  
X: [@valzalan](https://x.com/valzalan)

## Licence
This project uses a source-available licence ([Sustainable Use License Version 1.0](https://spdx.org/licenses/SUL-1.0.html)).
You are free to use and modify it for personal, non-commercial or internal business purposes.