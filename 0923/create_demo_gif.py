import os
from PIL import Image, ImageDraw, ImageFont

def generate_bingo_gif(output_path):
    font_path_en = "C:/Windows/Fonts/consola.ttf"
    font_path_zh = "C:/Windows/Fonts/msjh.ttc"
    
    font_mono = ImageFont.truetype(font_path_en, 18)
    font_zh = ImageFont.truetype(font_path_zh, 16)
    
    # 5x5 Bingo Logic
    side = 5
    cell_no = 25
    
    # Let's use the exact board numbers from the instructor's screenshot for familiarity
    # Row 0: [ 1, 15,  5,  4, 18] (with 1, 5, 18 marked)
    # Row 1: [25, 23, 12, 13,  6]
    # Row 2: [ 8, 20, 10, 24,  3] (with 10 marked)
    # Row 3: [16, 17,  2,  7, 21]
    # Row 4: [14,  9, 19, 22, 11] (with 14, 11 marked)
    numbers = [
         1, 15,  5,  4, 18,
        25, 23, 12, 13,  6,
         8, 20, 10, 24,  3,
        16, 17,  2,  7, 21,
        14,  9, 19, 22, 11
    ]
    
    selected = [0] * cell_no
    
    def mark(val):
        for i in range(cell_no):
            if numbers[i] == val and selected[i] == 0:
                selected[i] = 1
                break
                
    def get_lines():
        lines = 0
        # Rows
        for r in range(side):
            if all(selected[r * side + c] == 1 for c in range(side)):
                lines += 1
        # Cols
        for c in range(side):
            if all(selected[r * side + c] == 1 for r in range(side)):
                lines += 1
        # Main diag
        if all(selected[i * side + i] == 1 for i in range(side)):
            lines += 1
        # Anti diag
        if all(selected[i * side + (side - 1 - i)] == 1 for i in range(side)):
            lines += 1
        return lines

    def estimate():
        g_count = [0] * cell_no
        best_idx = -1
        max_score = -1
        for i in range(cell_no):
            if selected[i] > 0:
                continue
            if best_idx == -1:
                best_idx = i
            r = i // side
            c = i % side
            for j in range(side):
                if selected[j * side + c] == 1:
                    g_count[i] += 1
            for k in range(side):
                if selected[r * side + k] == 1:
                    g_count[i] += 1
            if r == c:
                for l in range(side):
                    if selected[l * side + l] == 1:
                        g_count[i] += 1
            if c == side - 1 - r:
                for m in range(side):
                    if selected[m * side + (side - 1 - m)] == 1:
                        g_count[i] += 1
            if g_count[i] > max_score:
                best_idx = i
                max_score = g_count[i]
        return best_idx, g_count

    # Frame generator
    char_w = 11
    line_h = 24
    img_w = 720
    img_h = 460
    
    def render_frame(left_subtext, input_text=""):
        img = Image.new("RGB", (img_w, img_h), color=(18, 18, 18))
        draw = ImageDraw.Draw(img)
        
        # Window title bar simulation
        draw.rectangle([0, 0, img_w, 28], fill=(32, 32, 32))
        draw.text((12, 6), "Console - AboutBingo.exe", fill=(200, 200, 200), font=font_mono)
        
        y_top = 45
        x_left = 20
        x_right = x_left + 29 * char_w
        
        bar = "+----+----+----+----+----+"
        
        # Left table (Current Board)
        draw.text((x_left, y_top), bar, fill=(220, 220, 220), font=font_mono)
        for r in range(side):
            y_row = y_top + (1 + r * 2) * line_h
            draw.text((x_left, y_row), "|", fill=(220, 220, 220), font=font_mono)
            for c in range(side):
                cell_idx = r * side + c
                cell_x = x_left + (1 + c * 5) * char_w
                if selected[cell_idx] == 1:
                    draw.text((cell_x, y_row), " # ", fill=(255, 230, 0), font=font_mono)
                else:
                    val_str = f" {numbers[cell_idx]:<2}"
                    draw.text((cell_x, y_row), val_str, fill=(220, 220, 220), font=font_mono)
                draw.text((cell_x + 4 * char_w, y_row), "|", fill=(220, 220, 220), font=font_mono)
            draw.text((x_left, y_row + line_h), bar, fill=(220, 220, 220), font=font_mono)
            
        # Right table (Evaluation Grid)
        _, g_count = estimate()
        draw.text((x_right, y_top), bar, fill=(180, 220, 255), font=font_mono)
        for r in range(side):
            y_row = y_top + (1 + r * 2) * line_h
            draw.text((x_right, y_row), "|", fill=(180, 220, 255), font=font_mono)
            for c in range(side):
                cell_idx = r * side + c
                cell_x = x_right + (1 + c * 5) * char_w
                score = g_count[cell_idx]
                score_str = f" {score:<2}"
                color = (0, 255, 180) if score >= 3 else ((200, 200, 200) if score > 0 else (100, 100, 100))
                draw.text((cell_x, y_row), score_str, fill=color, font=font_mono)
                draw.text((cell_x + 4 * char_w, y_row), "|", fill=(180, 220, 255), font=font_mono)
            draw.text((x_right, y_row + line_h), bar, fill=(180, 220, 255), font=font_mono)

        # Bottom info lines
        y_info = y_top + 11 * line_h + 8
        for line in left_subtext:
            if "Win" in line:
                draw.text((x_left, y_info), line, fill=(0, 255, 100), font=font_mono)
            elif "請輸入" in line:
                draw.text((x_left, y_info), line, fill=(240, 240, 240), font=font_zh)
            else:
                draw.text((x_left, y_info), line, fill=(220, 220, 220), font=font_mono)
            y_info += line_h
            
        if input_text:
            draw.text((x_left, y_info), input_text, fill=(255, 255, 255), font=font_mono)
            
        return img

    frames = []
    durations = []

    # Initial moves to set up a state like the instructor's screenshot:
    # 5 moves already played
    initial_moves = [5, 18, 10, 14, 11]
    for m in initial_moves:
        mark(m)
        
    # State 1: Computer just selected 1, lines: 0. Prompt for player.
    mark(1)
    lines = get_lines()
    msg = [
        "Computer selected 1.",
        f"lines:{lines}",
        "From Player:",
        "請輸入要標記的數值: "
    ]
    f1 = render_frame(msg, "")
    frames.append(f1); durations.append(1200)
    
    # State 2: Player enters 19 (which has highest score: 4!)
    f2 = render_frame(msg, "19")
    frames.append(f2); durations.append(1000)
    
    # State 3: Player marked 19! Now computer estimates and selects best
    mark(19)
    best_idx, g_count = estimate()
    comp_pick = numbers[best_idx]
    mark(comp_pick)
    lines = get_lines()
    
    msg2 = [
        f"Computer selected {comp_pick}.",
        f"lines:{lines}",
        "From Player:",
        "請輸入要標記的數值: "
    ]
    f3 = render_frame(msg2, "")
    frames.append(f3); durations.append(1500)
    
    # State 4: Player enters 12 (to pursue lines)
    f4 = render_frame(msg2, "12")
    frames.append(f4); durations.append(1000)
    
    mark(12)
    best_idx, g_count = estimate()
    comp_pick2 = numbers[best_idx]
    mark(comp_pick2)
    lines = get_lines()
    
    msg3 = [
        f"Computer selected {comp_pick2}.",
        f"lines:{lines}",
        "From Player:",
        "請輸入要標記的數值: "
    ]
    f5 = render_frame(msg3, "")
    frames.append(f5); durations.append(1500)

    # State 5: Player enters 24
    f6 = render_frame(msg3, "24")
    frames.append(f6); durations.append(1000)

    mark(24)
    best_idx, g_count = estimate()
    comp_pick3 = numbers[best_idx]
    mark(comp_pick3)
    lines = get_lines()
    
    # Suppose lines reach 3
    # Let's ensure lines >= 3 to demonstrate win condition
    # Complete row 0 (already 1, 5, 18, add 15, 4)
    mark(15)
    mark(4)
    lines = get_lines()
    
    msg_win = [
        f"Computer selected {comp_pick3}.",
        f"lines:{lines}",
        "You Win!"
    ]
    f7 = render_frame(msg_win, "")
    frames.append(f7); durations.append(2500)

    frames[0].save(
        output_path,
        save_all=True,
        append_images=frames[1:],
        duration=durations,
        loop=0
    )
    print(f"Animated GIF successfully saved to {output_path}")

if __name__ == "__main__":
    out = "C:/Users/ChengYu/Desktop/C#/0923/Bingo-Demo.gif"
    generate_bingo_gif(out)
