import os
import shutil
from PIL import Image, ImageDraw, ImageFont

col1_lines = [
    "Bulls & Cows Game:",
    "Your guess: 1234",
    "1234 => 0A2B",
    "",
    "Your guess: 543",
    "數字格式不符合！",
    "Your guess: 5678",
    "1234 => 0A2B",
    "5678 => 0A1B",
    "",
    "Your guess: 1295",
    "1234 => 0A2B",
    "5678 => 0A1B",
    "1295 => 0A1B",
    "",
    "Your guess: 1206",
    "",
    "1234 => 0A2B",
    "5678 => 0A1B",
    "1295 => 0A1B",
    "1206 => 0A0B",
    "3459 => 1A2B",
]

col2_lines = [
    "Your guess: 4389",
    "1234 => 0A2B",
    "5678 => 0A1B",
    "1295 => 0A1B",
    "1206 => 0A0B",
    "3459 => 1A2B",
    "4389 => 2A1B",
    "",
    "Your guess: 4739",
    "1234 => 0A2B",
    "5678 => 0A1B",
    "1295 => 0A1B",
    "1206 => 0A0B",
    "3459 => 1A2B",
    "4389 => 2A1B",
    "4739 => 1A3B",
]

col3_lines = [
    "Your guess: 4379",
    "1234 => 0A2B",
    "5678 => 0A1B",
    "1295 => 0A1B",
    "1206 => 0A0B",
    "3459 => 1A2B",
    "4389 => 2A1B",
    "4739 => 1A3B",
    "4379 => 2A2B",
    "",
    "Your guess: 7349",
    "1234 => 0A2B",
    "5678 => 0A1B",
    "1295 => 0A1B",
    "1206 => 0A0B",
    "3459 => 1A2B",
    "4389 => 2A1B",
    "4739 => 1A3B",
    "4379 => 2A2B",
    "7349 => 4A0B",
    "",
    "You've got the number, 7349.",
]

def render_image():
    font_size = 17
    line_height = 23
    col_width = 310
    margin_x = 24
    margin_y = 20

    width = margin_x * 2 + col_width * 3
    max_lines = max(len(col1_lines), len(col2_lines), len(col3_lines))
    height = margin_y * 2 + max_lines * line_height + 25

    img = Image.new("RGB", (width, height), "white")
    draw = ImageDraw.Draw(img)

    # Use Lucon for ascii and Microsoft JhengHei for Chinese
    font_en = ImageFont.truetype(r"C:\Windows\Fonts\lucon.ttf", font_size)
    font_zh = ImageFont.truetype(r"C:\Windows\Fonts\msjh.ttc", font_size)

    def draw_text_line(draw, x, y, text):
        curr_x = x
        for ch in text:
            if ord(ch) < 128:
                f = font_en
                draw.text((curr_x, y), ch, font=f, fill="black")
                curr_x += 10.5
            else:
                f = font_zh
                draw.text((curr_x, y), ch, font=f, fill="black")
                bbox = f.getbbox(ch)
                w = (bbox[2] - bbox[0]) if bbox else 17
                curr_x += max(w, 17)

    columns = [col1_lines, col2_lines, col3_lines]
    for col_idx, lines in enumerate(columns):
        col_x = margin_x + col_idx * col_width
        for line_idx, line in enumerate(lines):
            line_y = margin_y + line_idx * line_height
            draw_text_line(draw, col_x, line_y, line)

    target_path = r"c:\Users\ChengYu\Desktop\C#\0917\1\game_result.png"
    artifact_path = r"C:\Users\ChengYu\.gemini\antigravity-ide\brain\9d9e8bb2-0e11-4aae-b3fd-ddac85ec97c1\game_result.png"

    img.save(target_path)
    img.save(artifact_path)
    print("Saved to:", target_path, "and", artifact_path)

if __name__ == "__main__":
    render_image()
