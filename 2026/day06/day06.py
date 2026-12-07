import copy
from functools import reduce

def parse_data(data):
    result = {} 
    for row in data:
        pass1 = row.split('-')
        key = int(pass1[0])
        values = sorted([int(value) for value in pass1[1].split(',')])
        result[key] = values
    return result

def has_neighbor(grid, x, y, target):
    neighbors = [[-1, -1], [0, -1], [1, -1], [-1, 0], [1, 0], [-1, 1], [0, 1], [1, 1]]
    for dx, dy in neighbors:
        if x + dx < 0 or x + dx >= len(grid[y]) or y + dy < 0 or y + dy >= len(grid):
            continue
        if grid[y + dy][x + dx] == target:
            return True
    return False

def is_plotted(grid, target):
    for row in grid:
        if target in row:
            return True
    return False

def plot(grid, x, y, value):
    width = max([len(row) for row in grid])
    while y >= len(grid):
        grid.append([-1] * width)
    delta = x - width + 1
    if delta > 0:
        for i, row in enumerate(grid):
            grid[i] = row + [-1]*delta
    grid[y][x] = value

def get_commons(grid, connections_a, connections_b):
    return [num for num in connections_a if not is_plotted(grid, num) and num in connections_b]

def print_grid(grid):
    for row in grid:
        print(row)

def rotate_grid(grid):
    # Stolen from duck duck go's ai explaination.
    return [list(row) for row in zip(*grid[::-1])]

def find_cell(grid, target):
    for y, row in enumerate(grid):
        if target in row:
            x = row.index(target)
            return (x, y)
    return (-1, -1)

def populate_grid(data): 
    connectors = {} # all connections
    grid = []

    # get the unique values from the data.
    keys = set(reduce(lambda acc, current: acc + current, list(data.values())) + list(data.keys()))
    for key in keys:
        connections = [] 
        if key in data:
            connections = connections + data[key]        
        connections = connections + list(filter(lambda elem: key in data[elem], data))
        connectors[key] = connections

    current = list(filter(lambda cell: len(connectors[cell]) == 2, connectors))[0]
    grid = [[current]]
    candidates = connectors[current]
    candidates = list(filter(lambda candidate: not is_plotted(grid, candidate), candidates))
    candidates.sort(key=lambda x: len(connectors[x]))
    plot(grid, 1, 0, candidates[0])
    plot(grid, 0, 1, candidates[1])        
    commons = get_commons(grid, connectors[grid[1][0]], connectors[grid[0][1]])
    grid[1][1] = commons[0]
    num_plotted = 4
    column = 2

    while num_plotted < len(connectors):
        for i in range(column):
            candidates = connectors[grid[i][column - 1]]
            candidates = list(filter(lambda candidate: not is_plotted(grid, candidate), candidates))
            if len(candidates) > 0:
                plot(grid, i, column, candidates[0])
                num_plotted += 1

            candidates = connectors[grid[column - 1][i]]
            candidates = list(filter(lambda candidate: not is_plotted(grid, candidate), candidates))
            if len(candidates) > 0:
                plot(grid, column, i, candidates[0])
                num_plotted += 1

        candidates = get_commons(grid, connectors[grid[column][column - 1]], connectors[grid[column - 1][column]])
        candidates = list(filter(lambda candidate: not is_plotted(grid, candidate), candidates))
        if len(candidates) > 0:
            plot(grid, column, column, candidates[0])
            num_plotted += 1

        column += 1

    return grid

def grid_noflip(grid):
    return grid

def grid_flipx(grid):
    result = []
    for row in grid:
        result.append(list(reversed(row)))        
    return result

def grid_flipy(grid):
    result = []
    for i in range(len(grid) - 1, -1, -1):
        result.append(grid[i])
    return result

def grid_flipxy(grid):
    return grid_flipy(grid_flipx(grid))

def part_1(grid):
    height = len(grid)
    width = len(grid[0])

    return grid[int(height / 2)][int(width / 2)]

def part_2(grid, positions, target_id):
    #operations = [grid_noflip, grid_flipx, grid_flipy, grid_flipxy]
    result = (-1, -1)
    for i in range(4):
        if i == 0:
            current = copy.deepcopy(grid)
        else:
            current = rotate_grid(current)

        #for operation in operations:
        # test_grid = current #operation(current)
        onetwothree = [find_cell(current, 1), find_cell(current, 2), find_cell(current, 3)]
        offsets = []
        for i, t in enumerate(positions):
            offsets.append((t[0] - onetwothree[i][0], t[1] - onetwothree[i][1]))
        offsets = list(set(offsets))
        if len(offsets) == 1:
            dx, dy = offsets[0]
            cell = find_cell(current, target_id)
            result = (cell[0] + dx, cell[1] + dy)
    return result

def get_dx(rotation, dx, dy, size):
    rotation = rotation % 4
    result = dx
    if rotation == 0:
        result = dx
    elif rotation == 1:
        result = dy * -1
    elif rotation == 2:
        result = dx * -1
    else: # rotation == 3
        result = dy

    return result

def get_dy(rotation, dx, dy, size):
    rotation = rotation % 4
    result = dy
    if rotation == 0:
        result = dy
    elif rotation == 1:
        result = dx
    elif rotation == 2:
        result = dy * -1
    else: # rotation == 3
        result = dx * -1

    return result

if __name__ == '__main__':
    with open('input.txt', 'r', encoding='utf-8') as f:
        data = f.read()
    data = data.strip().splitlines()
    data = parse_data(data)
    # 1215 is too low.
    # 1533 is correct.
    grid = populate_grid(data)
    print(f"Part 1: {part_1(grid)}")
    # 49,42 is wrong.
    # 44,37 is correct off by 5,5, why?
    print(f"Part 2: {part_2(grid, [(47, 30), (29, 59), (56, 35)], 2026)}")