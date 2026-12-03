from PIL import Image

file = open('visualization.txt', 'r')
rows = file.read().splitlines()
w = max(len(line) for line in rows)
h = len(rows)
image = Image.new(mode='RGBA', size=(w, h), color = (0, 0, 0, 0))
lookup = {
    '.': (0, 0, 0, 0)
    ,'#': (255, 0, 0, 255)
    ,'-': (32, 196, 32, 255)
    ,'|': (32, 196, 32, 255)
    ,'@': (32, 127, 32, 255)
}
for y in range(h):
    for x in range(w):
        image.putpixel((x, y), lookup[rows[y][x]])

image.save('visualization.png')



