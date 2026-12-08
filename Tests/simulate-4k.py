import os
import sys
import xml.etree.ElementTree as ET
from PIL import Image, ImageDraw, ImageFont

ROOT = r"C:\OpenCode\ShowTimes"
OUT = r"C:\Users\49152\AppData\Local\Temp\opencode"
SKINS = [
    ("DefaultWideHD", os.path.join(ROOT, "Skins", "DefaultWideHD", "ShowTimesGUI.xml")),
    ("Backdrop", os.path.join(ROOT, "Skins", "Backdrop", "ShowTimesGUI.xml")),
    ("Apollo", os.path.join(ROOT, "Skins", "Apollo", "ShowTimesGUI.xml")),
    ("Generic", os.path.join(ROOT, "Skins", "Generic", "ShowTimesGUI.xml")),
]
SCALE = 2
W, H = 1920 * SCALE, 1080 * SCALE

PROPS = {
    "#st_status": "51 Filmeinträge von CinemaxX Berlin Potsdamer Platz.",
    "#st_provider": "SerpApi (Google Showtimes)",
    "#st_api_usage": "Free Plan: 231/250 searches left",
    "#st_theater": "Berlin - CinemaxX Berlin Potsdamer Platz",
    "#ShowTimes.Refresh": "Aktualisieren",
    "#ShowTimes.PreviousCinema": "Vorheriges Kino",
    "#ShowTimes.NextCinema": "Nächstes Kino",
    "#ShowTimes.NextUpdateLabel": "Nächste Aktualisierung",
    "#showtimes_nextupdate": "08.12. 13:40",
}

MOVIES = [
    "Heute  -  Die Tribute von Panem - Sunrise on the Reaping",
    "Heute  -  Wie verhext",
    "Heute  -  Lieblingsmenschen",
    "Heute  -  Asterix und das Königreich Nubien",
    "Heute  -  Meine Frau, unsere Schwiegertochter und ich",
    "Heute  -  Ebeneezer - Eine Weihnachtsgeschichte",
    "Heute  -  Violent Night - Eine tödliche Bescherung",
    "Heute  -  I Play Rocky",
    "Heute  -  Auf der Suche nach der Weihnachtswerkstatt",
    "Heute  -  Der perfekte Urlaub",
    "Heute  -  Wild Horse Nine",
]

DETAILS = [
    "Die Tribute von Panem - Sunrise on the Reaping",
    "Heute",
    "2026   7.6/10",
    "",
    "Kehren Sie in die Welt von Panem zurück - 24 Jahre vor",
    "den Ereignissen von \"Die Tribute von Panem\" -, beginnend am",
    "Morgen der Ernte für die 50. Hunger Games, auch bekannt",
    "als das zweite Jubiläum.",
    "",
    "Trailer: https://www.youtube.com/watch?v=Lk9nOAKNxgE",
    "",
    "Standard: 14:00, 16:50, 17:00, 18:00, 20:15,",
    "20:40, 20:45, 22:00, 22:40",
    "EPIC Large Format: 15:15, 19:00",
]

FONT_FILES = [
    r"C:\Windows\Fonts\segoeui.ttf",
    r"C:\Windows\Fonts\arial.ttf",
]


def font(size):
    for path in FONT_FILES:
        if os.path.exists(path):
            return ImageFont.truetype(path, size)
    return ImageFont.load_default()


def num(control, tag, default=0):
    value = control.findtext(tag)
    try:
        return int(float(value))
    except (TypeError, ValueError):
        return default


def font_size(control):
    name = (control.findtext("font") or "font11").lower()
    digits = "".join(ch for ch in name if ch.isdigit())
    return max(20, int(digits or 11) * 4)


def rect(control):
    return (
        num(control, "posX") * SCALE,
        num(control, "posY") * SCALE,
        num(control, "width") * SCALE,
        num(control, "height") * SCALE,
    )


def text_width(draw, text, f):
    box = draw.textbbox((0, 0), text, font=f)
    return box[2] - box[0]


def draw_label(draw, control):
    x, y, w, h = rect(control)
    text = control.findtext("label") or ""
    for key, value in PROPS.items():
        text = text.replace(key, value)
    if not text:
        return None
    f = font(font_size(control))
    color = control.findtext("textcolor") or "ffffffff"
    color = "#" + color[-6:]
    align = control.findtext("align") or "left"
    box = draw.textbbox((0, 0), text, font=f)
    th = box[3] - box[1]
    ty = y + max(0, (h - th) // 2) - box[1]
    if align == "right":
        tx = x + w - text_width(draw, text, f)
    elif align == "center":
        tx = x + (w - text_width(draw, text, f)) // 2
    else:
        tx = x
    draw.text((tx, ty), text, font=f, fill=color)
    return (tx, ty, tx + text_width(draw, text, f), ty + th)


def draw_image(draw, control, kind):
    x, y, w, h = rect(control)
    if kind == "background":
        draw.rectangle([x, y, x + w, y + h], fill="#05070a")
    elif kind == "fanart":
        for i in range(h):
            shade = 20 + int(30 * (i / max(1, h)))
            draw.line([(x, y + i), (x + w, y + i)], fill=(shade, shade + 6, shade + 10))
        draw.rectangle([x, y, x + w, y + h], outline="#1d2a33")
    elif kind == "content":
        draw.rectangle([x, y, x + w, y + h], fill="#0b1014")
        draw.rectangle([x, y, x + w, y + h], outline="#23303a")
    elif kind == "poster":
        for i in range(h):
            shade = 40 + int(90 * (i / max(1, h)))
            draw.line([(x, y + i), (x + w, y + i)], fill=(shade, shade - 10, 30))
        draw.rectangle([x, y, x + w, y + h], outline="#d8963c", width=2 * SCALE)
        f = font(28 * SCALE)
        label = "POSTER"
        draw.text((x + (w - text_width(draw, label, f)) // 2, y + h // 2 - 28),
                  label, font=f, fill="#f2e6d0")


def draw_button(draw, control):
    x, y, w, h = rect(control)
    draw.rounded_rectangle([x, y, x + w, y + h], radius=6 * SCALE,
                           fill="#182028", outline="#d8963c", width=SCALE)
    text = control.findtext("label") or ""
    for key, value in PROPS.items():
        text = text.replace(key, value)
    f = font(font_size(control))
    tw = text_width(draw, text, f)
    box = draw.textbbox((0, 0), text, font=f)
    draw.text((x + (w - tw) // 2, y + (h - (box[3] - box[1])) // 2 - box[1]),
              text, font=f, fill="#ffffff")


def draw_list(draw, control):
    x, y, w, h = rect(control)
    item_h = max(1, num(control, "itemHeight", 60) * SCALE)
    f = font(font_size(control))
    text_x = x + num(control, "textXOff", 8) * SCALE
    for index, movie in enumerate(MOVIES):
        top = y + index * item_h
        if top + item_h > y + h:
            break
        if index == 0:
            draw.rectangle([x, top, x + w, top + item_h], fill="#3a3f46")
            draw.rectangle([x, top, x + 4 * SCALE, top + item_h], fill="#d8963c")
        elif index % 2 == 0:
            draw.rectangle([x, top, x + w, top + item_h], fill="#111820")
        draw.text((text_x, top + (item_h - 44) // 2 - 4), movie, font=f, fill="#f2f2f2")


def wrap(draw, text, f, width):
    words = text.split()
    lines = []
    current = ""
    for word in words:
        candidate = word if not current else current + " " + word
        if text_width(draw, candidate, f) <= width or not current:
            current = candidate
        else:
            lines.append(current)
            current = word
    if current:
        lines.append(current)
    return lines


def draw_details(draw, control):
    x, y, w, h = rect(control)
    f = font(font_size(control))
    line_h = int(font_size(control) * 1.25)
    cursor = y
    for block in DETAILS:
        for line in wrap(draw, block, f, w) if block else [""]:
            if cursor + line_h > y + h:
                return
            draw.text((x, cursor), line, font=f, fill="#e6e6e6")
            cursor += line_h


def render(name, path):
    tree = ET.parse(path)
    root = tree.getroot()
    if root.findtext("id") != "7111992":
        raise SystemExit("unexpected window id in " + path)

    image = Image.new("RGB", (W, H), "#05070a")
    draw = ImageDraw.Draw(image)
    text_boxes = {}
    failures = []

    for control in root.find("controls"):
        if (control.findtext("visible") or "").lower() == "no":
            continue
        ctype = (control.findtext("type") or "").lower()
        desc = (control.findtext("description") or "").lower()
        cid = control.findtext("id")
        x, y, w, h = rect(control)
        if x < 0 or y < 0 or x + w > W or y + h > H:
            failures.append("control %s outside 3840x2160" % cid)
            continue
        if ctype == "image":
            kind = "background" if "background" in desc and cid == "0" else \
                   "fanart" if "fanart" in desc else \
                   "poster" if "poster" in desc else "content"
            draw_image(draw, control, kind)
        elif ctype == "label" or ctype == "fadelabel":
            box = draw_label(draw, control)
            if box:
                text_boxes[cid] = box
        elif ctype == "button":
            draw_button(draw, control)
        elif ctype == "listcontrol":
            draw_list(draw, control)
        elif ctype == "textboxscrollup":
            draw_details(draw, control)

    header = text_boxes.get("51")
    provider = text_boxes.get("58")
    status = text_boxes.get("53")
    usage = text_boxes.get("59")
    if header and provider and header[2] + 20 * SCALE > provider[0]:
        failures.append("header text overlaps provider text")
    if status and usage and status[2] + 20 * SCALE > usage[0]:
        failures.append("status text overlaps usage text")

    out = os.path.join(OUT, "showtimes-4k-%s.png" % name)
    image.save(out)
    if failures:
        print("FAIL: %s -> %s" % (name, "; ".join(failures)))
        return False
    print("PASS: %s 3840x2160 -> %s" % (name, out))
    return True


def main():
    ok = True
    for name, path in SKINS:
        ok = render(name, path) and ok
    print("PASS: 4K simulation" if ok else "FAIL: 4K simulation")
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
