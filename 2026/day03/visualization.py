import random
from PIL import Image, ImageDraw
from day03 import check_rotated_square

def visualize(rows, filename):
    frames = []
    points = []
    SCALE = 2
    count = 0
    batch = 5
    width = len(rows[0]) * SCALE
    height = len(rows) * SCALE
    image = Image.new("RGB", (width, height), color="black")
    frames.append(image)
    
    for row_num, row in enumerate(rows):
        points = points + [[i, row_num] for i, c in enumerate(row) if c == '#']

    for j in range(len(points) - 3):
        for i in range(j + 1, len(points)):
            a = points[j]
            b = points[i]
            dx = b[0] - a[0]
            dy = b[1] - a[1]
            x = a[0]
            y = a[1]
            if check_rotated_square(rows, x, y, dx, dy):
                img = image.copy()
                draw = ImageDraw.Draw(img)
                corners = [[x, y], [x + dx, y + dy], [x + dx - dy, y + dy + dx], [x - dy, y + dx]]
                color = 'hsl(%d, %d%%, %d%%)' % (random.randint(0, 359), 100, 50)
                #draw.line([corners[0], corners[1]], color)
                #draw.line([corners[1], corners[2]], color)
                #draw.line([corners[2], corners[3]], color)
                #draw.line([corners[3], corners[0]], color)
                draw.polygon(list(map(lambda row: list(map(lambda x: x * SCALE, row)), corners)), color)
                count += 1
                if count >= batch:
                    frames.append(img)
                    count = 0
                image = img
    frames.append(img)
    frames[0].save(filename, save_all=True, append_images=frames[1:], duration=1, loop=0, optimize=True)

if __name__ == "__main__":
    with open("input.txt", "r", encoding="utf-8") as f:
        program = f.read()
    program = program.strip()  
    program = program.splitlines()  
    visualize(program, 'visualization.gif')