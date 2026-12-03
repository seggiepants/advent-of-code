import re 
def check_square(rows, row, col, size):
    if col + size > len(rows):
        return False
    if row + size >= len(rows[row]) or row + size >= len(rows[row + size - 1]):
        return False

    return rows[row][col] == '#' and \
        rows[row][col + size] == '#' and \
        rows[row + size][col] == '#' and \
        rows[row + size][col + size] == '#'

def check_rotated_square(rows, x, y, dx, dy):
    if dx == 0 and dy == 0:
        return False
    
    points = [[x, y], [x + dx, y + dy], [x + dx - dy, y + dy + dx], [x - dy, y + dx]]
    for a, b in points:
        if a < 0 or b < 0 or b >= len(rows) or a >= len(rows[b]):
            return False

    return sum([1 for point in points if rows[point[1]][point[0]] == '#']) == len(points)

def square_key(x, y, dx, dy):
    points = [[x, y], [x + dx, y + dy], [x + dx - dy, y + dy + dx], [x - dy, y + dx]]
    points.sort()
    return ' '.join([','.join(str(n) for n in point) for point in points])

def part_01(rows):
    count = 0
    for row_num, row in enumerate(rows):
        # no need to process the last row
        if row_num == len(rows) - 1:
            break
        hits = [i for i, c in enumerate(row) if c == '#']
        for i in hits:
            # Skip the last one
            if i == hits[-1]:
                continue
            for j in hits:
                # Only operate on hits after this one
                if j <= i:
                    continue
                if check_square(rows, row_num, i, j - i):
                    count += 1

    return count

def part_02(rows):
    results = []
    points = []
    for row_num, row in enumerate(rows):
        points = points + [[i, row_num] for i, c in enumerate(row) if c == '#']


    for j in range(len(points) - 3):
        for i in range(j + 1, len(points)):
            a = points[j]
            b = points[i]
            dx = b[0] - a[0]
            dy = b[1] - a[1]
            if check_rotated_square(rows, a[0], a[1], dx, dy):
                results.append(square_key(a[0], a[1], dx, dy))

    unique = set(results)
    return len(unique)


if __name__ == "__main__":
    with open("input.txt", "r", encoding="utf-8") as f:
        program = f.read()
    program = program.strip()    
    print(part_01(program.splitlines()))
    
    print(part_02(program.splitlines()))