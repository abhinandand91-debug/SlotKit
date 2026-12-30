"""Draws the sample symbols and buttons as SVG files, and makes the sample sounds.
Run make-art.sh, which also turns the SVG files into the PNG files in shared/art."""
import math
import os
import random
import struct
import wave

HERE = os.path.dirname(os.path.abspath(__file__))
SHARED = os.path.join(HERE, "..", "..", "shared")


def gradient(name, top, bottom, middle=None):
    stop = f'<stop offset="0.5" stop-color="{middle}"/>' if middle else ""
    return (f'<linearGradient id="{name}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{top}"/>'
            f'{stop}<stop offset="1" stop-color="{bottom}"/></linearGradient>')


def ball(name, light, main, dark):
    return (f'<radialGradient id="{name}" cx="0.36" cy="0.3" r="0.75"><stop offset="0" stop-color="{light}"/>'
            f'<stop offset="0.45" stop-color="{main}"/><stop offset="1" stop-color="{dark}"/></radialGradient>')


def shine(x, y, width, height, turn=-25, strength=0.6):
    return (f'<ellipse cx="{x}" cy="{y}" rx="{width}" ry="{height}" fill="#ffffff" fill-opacity="{strength}" '
            f'transform="rotate({turn} {x} {y})"/>')


def star_points(center_x, center_y, outer, inner, points=5):
    corners = []
    for corner in range(points * 2):
        radius = outer if corner % 2 == 0 else inner
        angle = math.pi * corner / points - math.pi / 2
        corners.append(f"{center_x + radius * math.cos(angle):.1f},{center_y + radius * math.sin(angle):.1f}")
    return " ".join(corners)


GOLD = gradient("gold", "#fff3b0", "#c77c08", "#ffc62e")
LEAF = gradient("leaf", "#9be15d", "#1f8a3b")

SYMBOLS = {
    "seven": gradient("red", "#ff8a7a", "#a30d1f", "#ee2a36") + '|'
    '<path d="M44 40 H214 V86 C176 122 154 168 148 222 H88 C94 172 116 126 150 92 H92 V112 H44 Z" fill="url(#red)" stroke="#fff1c4" stroke-width="16" stroke-linejoin="round"/>'
    '<path d="M44 40 H214 V86 C176 122 154 168 148 222 H88 C94 172 116 126 150 92 H92 V112 H44 Z" fill="url(#red)" stroke="#8f0b1a" stroke-width="5" stroke-linejoin="round"/>'
    '<path d="M56 52 H202 V62 H56 Z" fill="#ffffff" fill-opacity="0.45"/>',
    "bell": GOLD + '|<circle cx="128" cy="208" r="22" fill="#b06a04" stroke="#6d3d00" stroke-width="5"/>'
    '<path d="M128 30 C78 34 72 88 70 126 C68 158 56 172 38 188 V200 H218 V188 C200 172 188 158 186 126 C184 88 178 34 128 30 Z" fill="url(#gold)" stroke="#8a4f00" stroke-width="6" stroke-linejoin="round"/>'
    '<path d="M44 178 H212" stroke="#8a4f00" stroke-opacity="0.5" stroke-width="6"/><circle cx="128" cy="30" r="13" fill="url(#gold)" stroke="#8a4f00" stroke-width="5"/>' + shine(98, 92, 11, 36, 10),
    "bar": gradient("bar", "#5b7cff", "#141b52", "#2a3aa8") + GOLD + '|'
    '<rect x="22" y="76" width="212" height="104" rx="18" fill="url(#gold)" stroke="#8a4f00" stroke-width="5"/><rect x="36" y="90" width="184" height="76" rx="9" fill="url(#bar)"/>'
    '<g fill="none" stroke="#ffffff" stroke-width="13" stroke-linejoin="round" stroke-linecap="round"><path d="M56 106 V150 H76 C90 150 90 128 76 128 H56 M76 128 C88 128 88 106 76 106 H56"/>'
    '<path d="M106 150 L126 106 L146 150 M113 137 H139"/><path d="M170 150 V106 H188 C204 106 204 130 188 130 H170 M186 130 L201 150"/></g>',
    "orange": ball("fruit", "#ffd68a", "#ff9416", "#cf4d00") + LEAF + '|<circle cx="128" cy="140" r="88" fill="url(#fruit)" stroke="#a84300" stroke-width="5"/>'
    '<path d="M128 56 C132 40 138 32 146 26" stroke="#6b3f12" stroke-width="10" stroke-linecap="round" fill="none"/><path d="M132 52 C150 18 196 20 210 44 C186 66 154 70 132 52 Z" fill="url(#leaf)" stroke="#14602a" stroke-width="4"/>' + shine(94, 102, 28, 15),
    "lemon": ball("fruit", "#fffbc2", "#ffe02e", "#d99a00") + LEAF + '|'
    '<path d="M36 164 C24 158 22 146 32 138 C38 88 96 48 156 66 C178 70 192 84 204 92 C222 88 236 102 226 118 C234 176 172 226 110 210 C78 204 54 188 36 164 Z" fill="url(#fruit)" stroke="#b07b00" stroke-width="5"/>'
    '<path d="M150 66 C158 28 204 24 218 42 C204 70 178 80 150 66 Z" fill="url(#leaf)" stroke="#14602a" stroke-width="4"/>' + shine(92, 112, 30, 14, -35),
    "cherry": ball("fruit", "#ff9d9d", "#e3172f", "#7d0418") + LEAF + '|<path d="M84 146 C92 96 120 58 166 36 M176 158 C180 116 178 72 166 36" stroke="#4f8a2a" stroke-width="10" fill="none" stroke-linecap="round"/>'
    '<path d="M164 38 C190 14 226 26 234 50 C206 68 178 62 164 38 Z" fill="url(#leaf)" stroke="#14602a" stroke-width="4"/>'
    '<circle cx="80" cy="172" r="52" fill="url(#fruit)" stroke="#5f0212" stroke-width="5"/><circle cx="178" cy="184" r="50" fill="url(#fruit)" stroke="#5f0212" stroke-width="5"/>' + shine(62, 152, 15, 9) + shine(160, 164, 15, 9),
    "grape": ball("fruit", "#dcb0ff", "#8e35d8", "#43107a") + LEAF + '|<path d="M128 62 C128 44 134 34 144 24" stroke="#6b3f12" stroke-width="10" stroke-linecap="round" fill="none"/>'
    '<path d="M130 58 C146 26 192 26 206 50 C184 72 154 76 130 58 Z" fill="url(#leaf)" stroke="#14602a" stroke-width="4"/>'
    + "".join(f'<circle cx="{x}" cy="{y}" r="30" fill="url(#fruit)" stroke="#360a63" stroke-width="4"/>' for x, y in ((78, 92), (128, 88), (178, 92), (102, 134), (154, 134), (128, 178)))
    + "".join(shine(x, y, 8, 5) for x, y in ((68, 80), (118, 76), (168, 80), (92, 122), (144, 122), (118, 166))) + '<circle cx="128" cy="216" r="22" fill="url(#fruit)" stroke="#360a63" stroke-width="4"/>',
    "wild": gradient("violet", "#ff7ad9", "#4c0f8f", "#a11fc4") + GOLD + f'|<polygon points="{star_points(128, 128, 120, 88, 12)}" fill="url(#gold)" stroke="#8a4f00" stroke-width="5" stroke-linejoin="round"/>'
    '<circle cx="128" cy="128" r="80" fill="url(#violet)" stroke="#fff3b0" stroke-width="5"/>'
    '<g fill="none" stroke="#ffffff" stroke-width="11" stroke-linejoin="round" stroke-linecap="round"><path d="M64 108 L74 148 L86 120 L98 148 L108 108"/><path d="M122 108 V148"/><path d="M138 108 V148 H154"/><path d="M168 108 V148 H174 C194 148 194 108 174 108 Z"/></g>',
    "star": gradient("sun", "#fffbd0", "#ff9500", "#ffd83d") + f'|<polygon points="{star_points(128, 138, 116, 54)}" fill="url(#sun)" stroke="#a85a00" stroke-width="8" stroke-linejoin="round"/>'
    f'<polygon points="{star_points(128, 138, 78, 37)}" fill="#ffffff" fill-opacity="0.35"/>' + shine(108, 92, 8, 26, 18, 0.8),
    "diamond": gradient("ice", "#e6ffff", "#0b6fc7", "#4fd0f7") + '|<path d="M70 48 H186 L236 106 L128 226 L20 106 Z" fill="url(#ice)" stroke="#08457e" stroke-width="7" stroke-linejoin="round"/>'
    '<path d="M70 48 L92 106 L128 48 L164 106 L186 48 M20 106 H236 M92 106 L128 226 L164 106" stroke="#ffffff" stroke-opacity="0.75" stroke-width="5" fill="none" stroke-linejoin="round"/><path d="M70 48 L92 106 H20 Z" fill="#ffffff" fill-opacity="0.45"/>',
    "chest": gradient("wood", "#c97a35", "#5a2a0c", "#8f4a1a") + GOLD + '|<path d="M30 116 C30 62 60 46 92 46 H164 C196 46 226 62 226 116 Z" fill="url(#wood)" stroke="#3a1904" stroke-width="6"/>'
    '<rect x="30" y="116" width="196" height="96" rx="8" fill="url(#wood)" stroke="#3a1904" stroke-width="6"/>'
    '<path d="M62 52 H86 V212 H62 Z M170 52 H194 V212 H170 Z" fill="url(#gold)" stroke="#8a4f00" stroke-width="3"/><rect x="26" y="106" width="204" height="20" rx="5" fill="url(#gold)" stroke="#8a4f00" stroke-width="4"/>'
    '<rect x="104" y="96" width="48" height="58" rx="9" fill="url(#gold)" stroke="#8a4f00" stroke-width="5"/><circle cx="128" cy="118" r="8" fill="#4a2500"/><path d="M128 120 V138" stroke="#4a2500" stroke-width="8" stroke-linecap="round"/>',
}

UI = {
    "panel": (96, gradient("panel", "#33276e", "#150f38") + GOLD + '|<rect x="3" y="3" width="90" height="90" rx="22" fill="url(#gold)"/><rect x="8" y="8" width="80" height="80" rx="17" fill="url(#panel)"/>'),
    "reel": (96, '<linearGradient id="reel" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#b9b3d6"/><stop offset="0.2" stop-color="#fbfaff"/><stop offset="0.8" stop-color="#fbfaff"/><stop offset="1" stop-color="#b9b3d6"/></linearGradient>|<rect x="1" y="1" width="94" height="94" rx="10" fill="url(#reel)"/>'),
    "button": (96, gradient("blue", "#7fa2ff", "#2a35a6", "#4b66ec") + '|<rect x="4" y="9" width="88" height="84" rx="22" fill="#12174f"/><rect x="4" y="3" width="88" height="82" rx="22" fill="url(#blue)" stroke="#dfe6ff" stroke-width="3"/>'),
    "plain": (8, '|<rect width="8" height="8" fill="#ffffff"/>'),
    "spin-button": (256, gradient("green", "#b8ff8a", "#0c7a2c", "#35c94b") + GOLD + '|<circle cx="128" cy="134" r="118" fill="#0a2a14" fill-opacity="0.6"/><circle cx="128" cy="126" r="118" fill="url(#gold)"/><circle cx="128" cy="126" r="102" fill="url(#green)" stroke="#0a5a20" stroke-width="4"/><ellipse cx="128" cy="78" rx="70" ry="34" fill="#ffffff" fill-opacity="0.25"/>'),
    "box": (256, gradient("lid", "#ffe07a", "#d98200", "#ffbf2e") + gradient("side", "#ff6f91", "#8a0f3c", "#d9245f") + '|<rect x="34" y="96" width="188" height="130" rx="14" fill="url(#side)" stroke="#5a0626" stroke-width="6"/><rect x="110" y="96" width="36" height="130" fill="url(#lid)"/><rect x="22" y="64" width="212" height="46" rx="12" fill="url(#side)" stroke="#5a0626" stroke-width="6"/><rect x="110" y="64" width="36" height="46" fill="url(#lid)"/><path d="M128 62 C96 10 48 30 74 56 C90 66 110 64 128 62 C160 10 208 30 182 56 C166 66 146 64 128 62 Z" fill="url(#lid)" stroke="#9c5a00" stroke-width="5"/>'),
}


def write_svg(folder, name, size, drawing):
    definitions, shapes = drawing.split("|", 1)
    path = os.path.join(HERE, "svg", f"{folder}--{name}.svg")
    with open(path, "w") as svg_file:
        svg_file.write(f'<svg xmlns="http://www.w3.org/2000/svg" width="{size}" height="{size}" viewBox="0 0 {size} {size}">'
                       f"<defs>{definitions}</defs>{shapes}</svg>\n")


RATE = 22050


def tone(frequency, seconds, volume=0.4, fade=6.0, slide=0.0):
    samples = []
    phase = 0.0
    for index in range(int(RATE * seconds)):
        time = index / RATE
        phase += 2 * math.pi * (frequency + slide * time) / RATE
        attack = min(1.0, time / 0.006)
        value = math.sin(phase) + 0.35 * math.sin(2 * phase) + 0.12 * math.sin(3 * phase)
        samples.append(volume * attack * math.exp(-fade * time) * value)
    return samples


def mix(parts, seconds):
    result = [0.0] * int(RATE * seconds)
    for start, samples in parts:
        for index, value in enumerate(samples):
            position = int(start * RATE) + index
            if position < len(result):
                result[position] += value
    return result


def thud():
    noise = random.Random(3)
    return [value + noise.uniform(-0.25, 0.25) * math.exp(-60 * index / RATE) for index, value in enumerate(tone(150, 0.16, 0.6, 26, -400))]


def write_sound(name, samples):
    peak = max(1.0, max(abs(value) for value in samples) / 0.9)
    with wave.open(os.path.join(SHARED, "sounds", name + ".wav"), "wb") as sound:
        sound.setnchannels(1)
        sound.setsampwidth(2)
        sound.setframerate(RATE)
        sound.writeframes(b"".join(struct.pack("<h", int(32000 * value / peak)) for value in samples))


for symbol_name, symbol_drawing in SYMBOLS.items():
    write_svg("symbols", symbol_name, 256, symbol_drawing)
for ui_name, (ui_size, ui_drawing) in UI.items():
    write_svg("ui", ui_name, ui_size, ui_drawing)

NOTES = [523.25, 659.25, 783.99, 1046.5, 1318.5]
write_sound("spin", mix([(0, tone(320, 0.18, 0.4, 14, 900)), (0.07, tone(520, 0.2, 0.3, 14, 900))], 0.3))
write_sound("reel-stop", thud())
write_sound("win", mix([(step * 0.09, tone(note, 0.5)) for step, note in enumerate(NOTES[:4])], 0.9))
write_sound("big-win", mix([(step * 0.11, tone(note, 0.9, 0.35, 3.5)) for step, note in enumerate(NOTES + NOTES[::-1][1:] + [1046.5, 1568])], 2.2))
write_sound("refused", mix([(0, tone(220, 0.16, 0.4, 9)), (0.14, tone(165, 0.3, 0.4, 9))], 0.45))
write_sound("pick", mix([(0, tone(880, 0.25, 0.4, 10)), (0.06, tone(1320, 0.3, 0.3, 10))], 0.4))
