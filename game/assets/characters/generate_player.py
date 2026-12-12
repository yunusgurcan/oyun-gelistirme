"""Standart Python kütüphanesiyle 16x16 karakter PNG'si üretir."""

from pathlib import Path
import struct
import zlib

PIXELS = [
    "................",
    ".....XXXXXX.....",
    "....XBBBBBBX....",
    "...XBBBBBBBBX...",
    "...XVVVVVVVVX...",
    "...XVVVVVVVVX...",
    "...XVVPPVVVVX...",
    "....XBBBBBBX....",
    "....XXYYYYXX....",
    "....XBBBBBBX....",
    "...XXBBBBBBXX...",
    "...XSBBSXSBBX...",
    "...XSBBSXSBBX...",
    "....XXSXXSXX....",
    "....XSSXXSSX....",
    "....XXXX.XXXX...",
]

PALETTE = {
    ".": (0, 0, 0, 0),
    "X": (26, 31, 53, 255),
    "B": (77, 166, 187, 255),
    "V": (178, 234, 247, 255),
    "Y": (251, 211, 107, 255),
    "S": (39, 100, 128, 255),
    "P": (255, 189, 134, 255),
}


def chunk(kind: bytes, data: bytes) -> bytes:
    return struct.pack(">I", len(data)) + kind + data + struct.pack(
        ">I", zlib.crc32(kind + data) & 0xFFFFFFFF
    )


def main() -> None:
    if len(PIXELS) != 16 or any(len(row) != 16 for row in PIXELS):
        raise ValueError("Karakter tam olarak 16x16 piksel olmalı")
    raw = b"".join(
        b"\x00" + b"".join(bytes(PALETTE[pixel]) for pixel in row)
        for row in PIXELS
    )
    png = b"\x89PNG\r\n\x1a\n"
    png += chunk(b"IHDR", struct.pack(">IIBBBBB", 16, 16, 8, 6, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(raw, 9))
    png += chunk(b"IEND", b"")
    Path(__file__).with_name("player.png").write_bytes(png)


if __name__ == "__main__":
    main()
