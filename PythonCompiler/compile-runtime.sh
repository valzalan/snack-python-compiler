#!/usr/bin/env bash
set -eo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
RUNTIME_DIR="$PROJECT_DIR/Runtime"
ASM_DIR="$RUNTIME_DIR/asm"

CC="${CC:-gcc}"
NASM="${NASM:-nasm}"

case "$(uname -s)" in
  Darwin)
    os=osx
    nasm_format=macho64
    call_native=call_native_sysv.nasm
    panic=panic_osx.nasm
    arch_flags=(-arch x86_64)
    ;;
  MINGW*|MSYS*)
    os=win
    nasm_format=win64
    call_native=call_native_win.nasm
    panic=panic_win.nasm
    arch_flags=()
    ;;
  *)
    echo "error: unsupported host OS: $(uname -s)" >&2
    echo "       supported: macOS and Windows (MSYS2/Git Bash); Linux/WSL is not supported" >&2
    exit 1
    ;;
esac

command -v "$CC" >/dev/null 2>&1 || {
  echo "error: compiler '$CC' not found in PATH" >&2
  exit 1
}
command -v "$NASM" >/dev/null 2>&1 || {
  echo "error: NASM '$NASM' not found in PATH" >&2
  exit 1
}

OUT_DIR="$PROJECT_DIR/Prebuilt/$os"
mkdir -p "$OUT_DIR"

sources=()
while IFS= read -r src; do
  sources+=("$src")
done < <(
  find "$RUNTIME_DIR" \
    -path "$RUNTIME_DIR/cmake-build-debug" -prune -o \
    -name '*.c' ! -name 'main.c' -print | sort
)

if [ "${#sources[@]}" -eq 0 ]; then
  echo "error: no runtime C sources found under $RUNTIME_DIR" >&2
  exit 1
fi

"$NASM" -f "$nasm_format" "$ASM_DIR/$call_native" -o "$OUT_DIR/call_native.o"
"$NASM" -f "$nasm_format" "$ASM_DIR/$panic" -o "$OUT_DIR/panic.o"

"$CC" -r -std=gnu23 -nostdlib \
  -iquote "$RUNTIME_DIR" \
  -iquote "$RUNTIME_DIR/objects" \
  -iquote "$RUNTIME_DIR/modules" \
  -DDEBUG=false -w -Wno-error=incompatible-pointer-types \
  "${arch_flags[@]}" \
  "${sources[@]}" \
  -o "$OUT_DIR/runtime.o"

echo "Wrote $os runtime objects to $OUT_DIR"
ls -l "$OUT_DIR/runtime.o" "$OUT_DIR/panic.o" "$OUT_DIR/call_native.o"